import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { AuthService } from './auth.service';
import { Account, BankingApiService, Communication, Complaint, Customer, ServiceRequest, Transaction } from './banking-api.service';

type DashboardTab = 'accounts' | 'complaints' | 'requests';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, DatePipe, RouterLink],
  template: `
    @if (loading()) {
      <section class="loading-panel"><span class="spinner"></span><b>Bringing the relationship into focus</b><span>Gathering profile, accounts, service history and conversations…</span></section>
    } @else if (error()) {
      <section class="error-panel"><span class="error-symbol">!</span><h2>We couldn’t load this relationship</h2><p>{{ error() }}</p><button class="primary-button" (click)="load()">Try again</button></section>
    } @else if (customer(); as profile) {
      <div class="back-row"><a routerLink="/customers">← &nbsp;Customer directory</a><span> / </span><span>{{ profile.fullName }}</span></div>
      <section class="profile-hero">
        <div class="profile-main">
          <div class="profile-avatar">{{ initials(profile.fullName) }}</div>
          <div class="profile-copy"><div class="profile-overline"><span class="eyebrow">CUSTOMER RELATIONSHIP</span><span class="active-tag"><i></i> Active customer</span></div>
            <h1>{{ profile.fullName }}</h1><p>{{ profile.email }} <span>·</span> {{ profile.phone }}</p>
            <div class="profile-tags"><span>{{ profile.segment }} relationship</span><span class="kyc-tag">{{ profile.kycStatus }} KYC</span></div>
          </div>
        </div>
        <div class="health-card"><div class="health-heading"><span>RELATIONSHIP HEALTH</span><span class="health-mark">✦</span></div><div class="health-value">{{ profile.relationshipHealthScore }}<small>/100</small></div><div class="health-track"><span [style.width.%]="profile.relationshipHealthScore"></span></div><div class="health-caption"><span>Relationship score</span><b>{{ healthLabel(profile.relationshipHealthScore) }}</b></div></div>
      </section>

      <section class="metric-row">
        <article class="metric-card"><div class="metric-icon accounts-icon">▤</div><div><span class="metric-label">TOTAL ACCOUNTS</span><b>{{ accounts().length }}</b><small>{{ activeAccountCount() }} active relationship accounts</small></div></article>
        <article class="metric-card"><div class="metric-icon balance-icon">$</div><div><span class="metric-label">TOTAL BALANCE</span><b>{{ totalBalance() | currency:'USD':'symbol':'1.0-0' }}</b><small>Across all customer accounts</small></div></article>
        <article class="metric-card"><div class="metric-icon complaint-icon">◷</div><div><span class="metric-label">OPEN COMPLAINTS</span><b>{{ openComplaintCount() }}</b><small>{{ overdueCount() }} past SLA · {{ escalatedCount() }} escalated</small></div></article>
        <article class="metric-card"><div class="metric-icon request-icon">⌁</div><div><span class="metric-label">PENDING APPROVAL</span><b>{{ pendingRequestCount() }}</b><small>Service requests awaiting review</small></div></article>
      </section>

      <nav class="tabs" aria-label="Customer information tabs">
        <button [class.selected]="activeTab() === 'accounts'" (click)="activeTab.set('accounts')"><span>▤</span> Accounts &amp; Ledger <small>{{ accounts().length }}</small></button>
        <button [class.selected]="activeTab() === 'complaints'" (click)="activeTab.set('complaints')"><span>◷</span> Complaints &amp; SLA <small>{{ complaints().length }}</small></button>
        <button [class.selected]="activeTab() === 'requests'" (click)="activeTab.set('requests')"><span>⌁</span> Service Requests &amp; Comms <small>{{ serviceRequests().length }}</small></button>
      </nav>

      @if (activeTab() === 'accounts') {
        <section class="tab-content">
          <div class="section-title"><div><span class="eyebrow">BANKING RELATIONSHIP</span><h2>Accounts &amp; ledger</h2></div><span class="section-meta">{{ accounts().length }} accounts · {{ transactions().length }} recent entries</span></div>
          @if (accounts().length) {
            <div class="account-grid">
              @for (account of accounts(); track account.id) {
                <article class="account-card"><div class="account-card-top"><span class="account-symbol">{{ accountType(account.accountType) === 'Savings' ? '◉' : '▤' }}</span><span class="account-status"><i></i>{{ accountStatus(account.status) }}</span></div><span class="account-kind">{{ accountType(account.accountType) }} ACCOUNT</span><b class="account-number">•••• {{ account.accountNumber.slice(-4) }}</b><div class="account-balance"><span>Available balance</span><b>{{ account.balance | currency:'USD':'symbol':'1.2-2' }}</b></div></article>
              }
            </div>
            <div class="ledger-card"><div class="ledger-heading"><div><h3>Recent activity</h3><span>Transactions across this customer’s accounts</span></div><span class="ledger-count">{{ transactions().length }} ENTRIES</span></div>
              <div class="ledger-scroll"><table><thead><tr><th>Transaction</th><th>Account</th><th>Date</th><th>Type</th><th class="amount-heading">Amount</th><th class="amount-heading">Balance after</th></tr></thead><tbody>
                @for (transaction of transactions(); track transaction.id) {
                  <tr><td><div class="transaction-description"><span class="transaction-symbol" [class.credit]="transaction.type === 'Credit' || transaction.type === 0">{{ transaction.type === 'Credit' || transaction.type === 0 ? '↓' : '↑' }}</span><span><b>{{ transaction.description || transactionType(transaction.type) }}</b><small>Ref · {{ transaction.referenceId.slice(0, 8) }}</small></span></div></td><td class="muted-cell">•••• {{ accountNumber(transaction.accountId) }}</td><td class="muted-cell">{{ transaction.timestamp | date:'MMM d, y · h:mm a' }}</td><td><span class="type-tag">{{ transactionType(transaction.type) }}</span></td><td class="amount-cell" [class.positive]="transaction.type === 'Credit' || transaction.type === 0">{{ transaction.type === 'Credit' || transaction.type === 0 ? '+' : '−' }}{{ transaction.amount | currency:'USD':'symbol':'1.2-2' }}</td><td class="muted-cell amount-cell">{{ transaction.balanceAfter | currency:'USD':'symbol':'1.2-2' }}</td></tr>
                } @empty { <tr><td colspan="6" class="empty-table">No ledger activity is available for these accounts.</td></tr> }
              </tbody></table></div>
            </div>
          } @else { <div class="empty-card"><span>▤</span><b>No accounts linked</b><p>This customer does not have any accounts in the current portfolio.</p></div> }
        </section>
      }

      @if (activeTab() === 'complaints') {
        <section class="tab-content">
          <div class="section-title"><div><span class="eyebrow">SERVICE EXPERIENCE</span><h2>Complaints &amp; SLA</h2></div><span class="section-meta">{{ openComplaintCount() }} open · {{ overdueCount() }} overdue</span></div>
          @if (complaints().length) {
            <div class="complaint-list">
              @for (complaint of complaints(); track complaint.id) {
                <article class="complaint-card"><div class="complaint-priority" [class.high-priority]="priorityLevel(complaint.priority) >= 2">{{ priorityLabel(complaint.priority).slice(0, 1) }}</div><div class="complaint-main"><div class="complaint-topline"><span class="ticket-number">{{ complaint.ticketNumber }}</span><span class="priority-text">{{ priorityLabel(complaint.priority) }} priority</span><span class="badge overdue" *ngIf="isOverdue(complaint)">Overdue</span><span class="badge escalated" *ngIf="isEscalated(complaint)">Escalated</span></div><h3>{{ complaint.subject }}</h3><p>{{ complaint.description }}</p><div class="complaint-meta"><span>{{ complaint.category }}</span><span>·</span><span>Opened {{ complaint.createdAt | date:'MMM d, y' }}</span><span>·</span><span>Assigned to {{ complaint.assignedTo || 'Service team' }}</span></div></div><div class="complaint-state"><span class="status-pill" [class.state-open]="!isResolved(complaint)">{{ statusLabel(complaint.status) }}</span><small>SLA due {{ complaint.slaDueAt | date:'MMM d, h:mm a' }}</small></div></article>
              }
            </div>
          } @else { <div class="empty-card"><span>◷</span><b>No complaints on record</b><p>There are no service tickets associated with this customer.</p></div> }
        </section>
      }

      @if (activeTab() === 'requests') {
        <section class="tab-content requests-tab">
          <div class="section-title"><div><span class="eyebrow">CUSTOMER ACTIVITY</span><h2>Service requests &amp; communications</h2></div><span class="section-meta">{{ serviceRequests().length }} requests · {{ communications().length }} interactions</span></div>
          <div class="requests-layout">
            <section class="request-column"><div class="subsection-heading"><h3>Service requests</h3><span>{{ serviceRequests().length }}</span></div>
              @if (serviceRequests().length) {
                @for (request of serviceRequests(); track request.id) {
                  <article class="request-card"><div class="request-card-heading"><span class="request-icon">⌁</span><span class="request-type">{{ requestType(request.requestType) }}</span><span class="status-pill request-status" [class.pending]="isPending(request.status)">{{ statusLabel(request.status) }}</span></div><div class="request-number">{{ request.requestNumber }}</div><div class="request-details"><span>Created {{ request.createdAt | date:'MMM d, y' }}</span><span>Requested by <b>{{ request.requestedBy }}</b></span></div>
                    @if (request.approvalNotes) { <div class="approval-note">“{{ request.approvalNotes }}”</div> }
                    @if (isPending(request.status)) {
                      @if (isOwnRequest(request)) { <div class="maker-note">Maker-checker control: the requester cannot approve their own request.</div> }
                      <div class="decision-actions"><button class="approve-button" [disabled]="isOwnRequest(request) || busyRequestId() === request.id" (click)="decide(request, 'approve')">{{ busyRequestId() === request.id ? 'Saving…' : 'Approve request' }}</button><button class="reject-button" [disabled]="isOwnRequest(request) || busyRequestId() === request.id" (click)="decide(request, 'reject')">Reject</button></div>
                    }
                  </article>
                }
              } @else { <div class="empty-card compact"><b>No service requests</b><p>Requests will appear here as they are created.</p></div> }
              @if (actionError()) { <div class="error-banner" role="alert">{{ actionError() }}</div> }
            </section>
            <section class="timeline-column"><div class="subsection-heading"><h3>Communication timeline</h3><span>{{ communications().length }}</span></div>
              @if (communications().length) {
                <div class="timeline">
                  @for (entry of communications(); track entry.id) {
                    <article class="timeline-entry"><span class="timeline-marker" [class.inbound]="entry.direction === 'Inbound' || entry.direction === 0">{{ channelGlyph(entry.channel) }}</span><div class="timeline-copy"><div class="timeline-meta"><b>{{ channelLabel(entry.channel) }}</b><span>{{ entry.occurredAt | date:'MMM d · h:mm a' }}</span></div><h4>{{ entry.subject }}</h4><p>{{ entry.summary }}</p><span class="direction-label">{{ directionLabel(entry.direction) }}</span></div></article>
                  }
                </div>
              } @else { <div class="empty-card compact"><b>No communications yet</b><p>Customer conversations will appear here.</p></div> }
            </section>
          </div>
        </section>
      }
    }
  `,
  styles: [`
    :host{display:block;color:#19332d}.back-row{display:flex;gap:8px;align-items:center;margin:3px 0 15px;color:#a0aaa4;font-size:10px}.back-row a{color:#60796b;text-decoration:none}.back-row a:hover{color:#1a493e}.profile-hero{display:flex;justify-content:space-between;align-items:center;gap:25px;padding:24px 28px;border:1px solid #e8ebe4;border-radius:11px;background:linear-gradient(112deg,#fff 58%,#f6f7f1);box-shadow:0 6px 24px rgba(30,57,47,.035)}.profile-main{display:flex;align-items:center;gap:18px;min-width:0}.profile-avatar{width:63px;height:63px;flex:none;border-radius:50%;display:grid;place-items:center;background:#e6ede5;color:#456a58;font:500 21px Georgia,serif}.profile-copy{min-width:0}.profile-overline{display:flex;align-items:center;gap:12px}.eyebrow{font-size:9px;letter-spacing:.15em;font-weight:700;color:#9b8052}.active-tag{display:flex;align-items:center;gap:6px;color:#548262;font-size:9px}.active-tag i,.account-status i{width:6px;height:6px;border-radius:50%;background:#76a984}.profile-copy h1{font:400 27px/1.2 Georgia,serif;letter-spacing:-.03em;margin:8px 0 5px}.profile-copy p{margin:0;color:#7e8b84;font-size:11px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.profile-copy p span{padding:0 6px;color:#b5beb7}.profile-tags{display:flex;gap:7px;margin-top:12px}.profile-tags>span{padding:5px 8px;border-radius:15px;background:#eff2ec;color:#6b7b70;font-size:9px}.profile-tags .kyc-tag{background:#e8f2e9;color:#50775b}.health-card{width:225px;flex:none;padding:15px 16px;border:1px solid #e9ece5;border-radius:8px;background:#fff}.health-heading{display:flex;justify-content:space-between;color:#8b968f;font-size:8px;letter-spacing:.12em;font-weight:700}.health-mark{color:#b4945e;font-size:14px}.health-value{font:400 30px Georgia,serif;color:#274c3f;margin:6px 0 5px}.health-value small{font:400 11px Arial,sans-serif;color:#9ba59e}.health-track{height:5px;border-radius:5px;background:#edf0e9;overflow:hidden}.health-track span{height:100%;display:block;border-radius:5px;background:linear-gradient(90deg,#6e9a79,#afba77)}.health-caption{display:flex;justify-content:space-between;margin-top:7px;color:#99a39d;font-size:9px}.health-caption b{color:#64816c;font-weight:600}.metric-row{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:12px;margin:14px 0 20px}.metric-card{display:flex;align-items:center;gap:13px;padding:15px 16px;border:1px solid #e9ece5;border-radius:9px;background:#fff;min-width:0}.metric-icon{width:35px;height:35px;flex:none;border-radius:9px;display:grid;place-items:center;font-size:16px}.accounts-icon{background:#edf2e9;color:#607f5d}.balance-icon{background:#f4efe4;color:#a1864c}.complaint-icon{background:#f6eeeb;color:#ad7561}.request-icon{background:#edf0f5;color:#7181a0}.metric-card>div:last-child{min-width:0}.metric-label{display:block;color:#929d96;font-size:8px;letter-spacing:.09em;font-weight:700;white-space:nowrap}.metric-card b{display:block;margin:4px 0 2px;color:#263d33;font:400 20px Georgia,serif}.metric-card small{display:block;color:#9ba49e;font-size:9px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.tabs{display:flex;gap:4px;border-bottom:1px solid #e4e9e1;overflow-x:auto}.tabs button{position:relative;display:flex;align-items:center;gap:8px;white-space:nowrap;border:0;background:transparent;padding:12px 14px;color:#829087;font-size:11px;cursor:pointer}.tabs button>span{font-size:14px}.tabs button small{display:grid;place-items:center;min-width:18px;height:18px;padding:0 4px;border-radius:10px;background:#f0f2ed;color:#75847a;font-size:9px}.tabs button.selected{color:#1a493e;font-weight:700}.tabs button.selected:after{content:"";position:absolute;bottom:-1px;left:12px;right:12px;height:2px;background:#39735e;border-radius:2px}.tabs button.selected small{background:#e8f0e9;color:#52785d}.tab-content{padding-top:20px;padding-bottom:24px}.section-title{display:flex;justify-content:space-between;align-items:flex-end;margin-bottom:15px}.section-title h2{font:400 23px Georgia,serif;letter-spacing:-.025em;margin:5px 0 0}.section-meta{font-size:10px;color:#99a39c;padding-bottom:2px}.account-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:12px;margin-bottom:16px}.account-card{padding:16px;border:1px solid #e8ebe4;border-radius:9px;background:linear-gradient(140deg,#fff,#fbfcf9)}.account-card-top{display:flex;justify-content:space-between;align-items:center}.account-symbol{width:30px;height:30px;border-radius:8px;display:grid;place-items:center;background:#edf2e9;color:#668267}.account-status{display:flex;align-items:center;gap:5px;color:#64816c;font-size:9px}.account-kind{display:block;margin-top:14px;color:#8c9a90;font-size:8px;letter-spacing:.13em;font-weight:700}.account-number{display:block;margin-top:5px;color:#283d34;font-size:14px;letter-spacing:.04em}.account-balance{display:flex;justify-content:space-between;align-items:center;border-top:1px solid #eef0ea;margin-top:15px;padding-top:11px}.account-balance span{font-size:9px;color:#98a29b}.account-balance b{font:400 15px Georgia,serif;color:#26483b}.ledger-card{border:1px solid #e8ebe4;border-radius:9px;background:#fff;overflow:hidden}.ledger-heading{display:flex;justify-content:space-between;align-items:center;padding:15px 17px;border-bottom:1px solid #edf0ea}.ledger-heading h3,.subsection-heading h3{margin:0;color:#344a3f;font:400 15px Georgia,serif}.ledger-heading span:not(.ledger-count){display:block;color:#9ba59e;font-size:9px;margin-top:4px}.ledger-count{font-size:8px;letter-spacing:.1em;color:#9aa39c}.ledger-scroll{overflow:auto}table{width:100%;border-collapse:collapse;min-width:720px}th{text-align:left;padding:10px 15px;background:#fafbf8;color:#98a29b;font-size:8px;text-transform:uppercase;letter-spacing:.09em}td{padding:12px 15px;border-top:1px solid #f0f2ed;font-size:10px}.transaction-description{display:flex;align-items:center;gap:9px}.transaction-symbol{display:grid;place-items:center;width:25px;height:25px;border-radius:50%;background:#faeeeb;color:#b87360;font-size:13px}.transaction-symbol.credit{background:#eaf3ea;color:#608765}.transaction-description b{display:block;max-width:180px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;color:#3a4b41;font-size:10px}.transaction-description small{display:block;color:#a0aaa3;font-size:8px;margin-top:3px}.muted-cell{color:#8f9b93}.type-tag{padding:4px 7px;border-radius:12px;background:#f2f4ef;color:#728075;font-size:8px}.amount-heading{text-align:right}.amount-cell{text-align:right;white-space:nowrap;color:#a05d51}.amount-cell.positive{color:#54815f}.empty-table{text-align:center;padding:28px;color:#9aa49c}.empty-card{display:flex;flex-direction:column;align-items:center;justify-content:center;min-height:180px;padding:25px;text-align:center;border:1px dashed #dfe5dc;border-radius:9px;background:#fbfcf9}.empty-card>span{color:#91a393;font-size:22px;margin-bottom:10px}.empty-card b{font:400 16px Georgia,serif;color:#475c4f}.empty-card p{margin:6px 0 0;color:#9aa49d;font-size:10px}.empty-card.compact{min-height:100px;padding:18px}.complaint-list{display:grid;gap:9px}.complaint-card{display:grid;grid-template-columns:34px minmax(0,1fr) 140px;gap:13px;align-items:start;padding:16px;border:1px solid #e8ebe4;border-radius:9px;background:#fff}.complaint-priority{width:31px;height:31px;display:grid;place-items:center;border-radius:9px;background:#edf2e9;color:#70876d;font:600 13px Georgia,serif}.complaint-priority.high-priority{background:#f7eeea;color:#b77a63}.complaint-topline{display:flex;align-items:center;gap:8px;flex-wrap:wrap}.ticket-number{color:#a18a5f;font-size:9px;font-weight:700;letter-spacing:.04em}.priority-text{color:#9aa49e;font-size:9px}.badge{padding:4px 7px;border-radius:12px;font-size:8px;font-weight:600}.badge.overdue{background:#f9ebe8;color:#ad5c50}.badge.escalated{background:#f5eee1;color:#9b7540}.complaint-main h3{margin:7px 0 4px;font:400 15px Georgia,serif;color:#34493f}.complaint-main p{margin:0;color:#89958d;font-size:10px;line-height:1.55}.complaint-meta{display:flex;gap:7px;flex-wrap:wrap;margin-top:10px;color:#a0aaa3;font-size:8px}.complaint-state{display:flex;align-items:flex-end;flex-direction:column;gap:8px}.status-pill{display:inline-block;padding:5px 8px;border-radius:14px;background:#f2f3ef;color:#78837b;font-size:8px}.status-pill.state-open{background:#edf2e9;color:#648066}.status-pill.pending{background:#f5f0e3;color:#997944}.complaint-state small{color:#a0aaa3;font-size:8px;text-align:right}.requests-tab{padding-bottom:35px}.requests-layout{display:grid;grid-template-columns:minmax(0,1.04fr) minmax(0,.96fr);gap:15px}.request-column,.timeline-column{min-width:0}.subsection-heading{display:flex;align-items:center;gap:8px;margin-bottom:10px}.subsection-heading>span{display:grid;place-items:center;min-width:18px;height:18px;padding:0 4px;border-radius:10px;background:#eef1eb;color:#78877b;font-size:9px}.request-card{margin-bottom:9px;padding:14px;border:1px solid #e8ebe4;border-radius:9px;background:#fff}.request-card-heading{display:flex;align-items:center;gap:8px}.request-icon{width:27px;height:27px;display:grid;place-items:center;border-radius:8px;background:#edf1f4;color:#73839b}.request-type{flex:1;color:#354b40;font-size:11px;font-weight:650}.request-status{white-space:nowrap}.request-number{margin:10px 0 8px;color:#a18a5f;font-size:9px;font-weight:700;letter-spacing:.045em}.request-details{display:flex;flex-wrap:wrap;gap:10px;color:#9aa49c;font-size:8px}.request-details b{color:#68786c;font-weight:600}.approval-note{margin-top:10px;padding:9px 10px;border-left:2px solid #d5c192;background:#faf9f4;color:#777e73;font-size:9px;line-height:1.5}.maker-note{margin-top:10px;padding:8px 9px;border-radius:5px;background:#f8f3e8;color:#927449;font-size:8px;line-height:1.45}.decision-actions{display:flex;gap:7px;margin-top:11px}.decision-actions button{height:29px;padding:0 11px;border-radius:5px;font-size:9px;font-weight:650;cursor:pointer}.approve-button{border:1px solid #28644f;background:#28644f;color:#fff}.reject-button{border:1px solid #e4e8e1;background:#fff;color:#7c8980}.decision-actions button:disabled{opacity:.45;cursor:not-allowed}.timeline{position:relative;padding-left:13px}.timeline:before{content:"";position:absolute;top:11px;bottom:15px;left:12px;width:1px;background:#e4e9e1}.timeline-entry{position:relative;display:flex;gap:10px;padding-bottom:15px}.timeline-marker{z-index:1;flex:none;width:25px;height:25px;border:3px solid #f8faf6;border-radius:50%;display:grid;place-items:center;background:#e9eef2;color:#708197;font-size:9px}.timeline-marker.inbound{background:#e9f1e7;color:#668365}.timeline-copy{min-width:0;flex:1;padding:1px 0 9px;border-bottom:1px solid #edf0ea}.timeline-meta{display:flex;justify-content:space-between;gap:7px;color:#9aa49d;font-size:8px}.timeline-meta b{color:#748379;font-weight:650}.timeline-copy h4{margin:6px 0 4px;color:#394e43;font-size:10px;font-weight:650}.timeline-copy p{margin:0;color:#89958d;font-size:9px;line-height:1.5}.direction-label{display:inline-block;margin-top:6px;color:#a3aca6;font-size:7px;text-transform:uppercase;letter-spacing:.08em}.error-banner{padding:10px;border-radius:6px;background:#fbefed;color:#a13b36;font-size:10px}.loading-panel,.error-panel{min-height:55vh;display:flex;flex-direction:column;justify-content:center;align-items:center;text-align:center;gap:10px;color:#849188}.loading-panel b{font:400 18px Georgia,serif;color:#3e5548}.loading-panel>span:last-child,.error-panel p{font-size:11px}.spinner{width:25px;height:25px;border:2px solid #e4ebe1;border-top-color:#51806b;border-radius:50%;animation:spin .8s linear infinite}.error-symbol{width:34px;height:34px;display:grid;place-items:center;border-radius:50%;background:#f9ebe8;color:#a7544c;font:18px Georgia,serif}.error-panel h2{margin:3px 0 0;font:400 22px Georgia,serif;color:#354a3e}.error-panel p{max-width:380px;color:#87938b}.primary-button{border:0;border-radius:6px;padding:10px 15px;background:#1a493e;color:#fff;font-size:10px;cursor:pointer}@keyframes spin{to{transform:rotate(360deg)}}@media(max-width:1000px){.metric-row{grid-template-columns:repeat(2,minmax(0,1fr))}.account-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.requests-layout{grid-template-columns:1fr}}@media(max-width:650px){.profile-hero{align-items:flex-start;flex-direction:column;padding:17px}.profile-main{gap:12px}.profile-avatar{width:48px;height:48px;font-size:17px}.profile-copy h1{font-size:21px}.profile-copy p{max-width:220px;font-size:9px}.profile-overline{flex-wrap:wrap;gap:7px}.health-card{width:auto;align-self:stretch}.metric-row{grid-template-columns:repeat(2,minmax(0,1fr));gap:8px}.metric-card{gap:9px;padding:12px 10px}.metric-icon{width:29px;height:29px}.metric-card b{font-size:17px}.metric-card small{font-size:8px}.metric-label{font-size:7px}.tabs button{padding:11px 9px;font-size:9px;gap:5px}.tabs button>span{font-size:11px}.section-title{align-items:flex-start;gap:8px}.section-title h2{font-size:20px}.section-meta{font-size:8px;text-align:right}.account-grid{grid-template-columns:1fr}.complaint-card{grid-template-columns:29px minmax(0,1fr);gap:8px;padding:12px}.complaint-state{grid-column:2;align-items:flex-start;flex-direction:row}.complaint-state small{text-align:left}.requests-layout{gap:22px}}
  `]
})
export class CustomerDashboardComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(BankingApiService);
  private readonly auth = inject(AuthService);
  private customerId = '';

  customer = signal<Customer | null>(null);
  accounts = signal<Account[]>([]);
  transactions = signal<Transaction[]>([]);
  complaints = signal<Complaint[]>([]);
  serviceRequests = signal<ServiceRequest[]>([]);
  communications = signal<Communication[]>([]);
  activeTab = signal<DashboardTab>('accounts');
  loading = signal(true);
  error = signal('');
  actionError = signal('');
  busyRequestId = signal('');

  ngOnInit(): void {
    this.customerId = this.route.snapshot.paramMap.get('id') ?? '';
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set('');
    forkJoin({
      customer: this.api.getCustomer(this.customerId),
      accounts: this.api.getAccounts(this.customerId),
      complaints: this.api.getComplaints(this.customerId),
      requests: this.api.getServiceRequests(this.customerId),
      communications: this.api.getCommunications(this.customerId)
    }).pipe(
      switchMap(data => (data.accounts.length ? forkJoin(data.accounts.map(account => this.api.getTransactions(account.id))) : of([])).pipe(
        switchMap(transactionLists => of({ ...data, transactions: transactionLists.flat() }))
      ))
    ).subscribe({
      next: data => {
        this.customer.set(data.customer);
        this.accounts.set(data.accounts);
        this.complaints.set(data.complaints);
        this.serviceRequests.set(data.requests);
        this.communications.set([...data.communications].sort((a, b) => Date.parse(b.occurredAt) - Date.parse(a.occurredAt)));
        this.transactions.set([...data.transactions].sort((a, b) => Date.parse(b.timestamp) - Date.parse(a.timestamp)));
        this.loading.set(false);
      },
      error: () => {
        this.error.set('A service could not be reached. Confirm the APIs and database are running, then try again.');
        this.loading.set(false);
      }
    });
  }

  totalBalance(): number { return this.accounts().reduce((sum, account) => sum + account.balance, 0); }
  activeAccountCount(): number { return this.accounts().filter(account => this.accountStatus(account.status).toLowerCase() === 'active').length; }
  openComplaintCount(): number { return this.complaints().filter(complaint => !this.isResolved(complaint)).length; }
  overdueCount(): number { return this.complaints().filter(complaint => this.isOverdue(complaint)).length; }
  escalatedCount(): number { return this.complaints().filter(complaint => this.isEscalated(complaint)).length; }
  pendingRequestCount(): number { return this.serviceRequests().filter(request => this.isPending(request.status)).length; }
  initials(name: string): string { return name.split(/\s+/).slice(0, 2).map(part => part[0] ?? '').join('').toUpperCase(); }
  healthLabel(score: number): string { return score >= 85 ? 'Excellent' : score >= 70 ? 'Healthy' : score >= 50 ? 'Watch' : 'At risk'; }
  accountNumber(accountId: string): string { return this.accounts().find(account => account.id === accountId)?.accountNumber.slice(-4) ?? '—'; }
  accountType(value: string | number): string { return this.enumLabel(value, ['Savings', 'Current']); }
  accountStatus(value: string | number): string { return this.enumLabel(value, ['Active', 'Frozen']); }
  transactionType(value: string | number): string { return this.enumLabel(value, ['Credit', 'Debit', 'Transfer']); }
  requestType(value: string | number): string { return this.enumLabel(value, ['ChequeBook', 'DebitCard', 'AddressUpdate', 'CardBlock', 'LimitChange']).replace(/([a-z])([A-Z])/g, '$1 $2'); }
  statusLabel(value: string | number): string {
    if (typeof value === 'string') return value.replace(/([a-z])([A-Z])/g, '$1 $2');
    return ['Pending approval', 'Approved', 'Rejected', 'Completed', 'Open', 'In progress', 'Escalated', 'Resolved', 'Closed'][value] ?? 'Unknown';
  }
  priorityLabel(value: string | number): string { return this.enumLabel(value, ['Low', 'Medium', 'High', 'Critical']); }
  priorityLevel(value: string | number): number { return typeof value === 'number' ? value : ['Low', 'Medium', 'High', 'Critical'].indexOf(value); }
  isPending(value: string | number): boolean { return typeof value === 'number' ? value === 0 : value === 'PendingApproval'; }
  isResolved(complaint: Complaint): boolean { return [3, 4].includes(Number(complaint.status)) || complaint.status === 'Resolved' || complaint.status === 'Closed'; }
  isOverdue(complaint: Complaint): boolean { return !this.isResolved(complaint) && Date.parse(complaint.slaDueAt) < Date.now(); }
  isEscalated(complaint: Complaint): boolean { return complaint.status === 'Escalated' || complaint.status === 2 || !!complaint.escalatedAt; }
  isOwnRequest(request: ServiceRequest): boolean { return !!this.auth.username && request.requestedBy.toLowerCase() === this.auth.username.toLowerCase(); }
  channelLabel(value: string | number): string { return this.enumLabel(value, ['Email', 'SMS', 'Call', 'InAppPortal']); }
  channelGlyph(value: string | number): string { return ['✉', '▣', '◔', '⌂'][typeof value === 'number' ? value : ['Email', 'SMS', 'Call', 'InAppPortal'].indexOf(value)] ?? '•'; }
  directionLabel(value: string | number): string { return (typeof value === 'number' ? value === 0 : value === 'Inbound') ? 'INBOUND' : 'OUTBOUND'; }

  decide(request: ServiceRequest, decision: 'approve' | 'reject'): void {
    this.actionError.set('');
    this.busyRequestId.set(request.id);
    this.api.decideServiceRequest(request.id, decision).subscribe({
      next: updated => {
        this.serviceRequests.update(requests => requests.map(item => item.id === updated.id ? updated : item));
        this.api.getCommunications(this.customerId).subscribe({
          next: entries => this.communications.set([...entries].sort((a, b) => Date.parse(b.occurredAt) - Date.parse(a.occurredAt))),
          error: () => this.actionError.set('The request decision was saved, but the communication timeline could not be refreshed.')
        });
        this.busyRequestId.set('');
      },
      error: error => {
        this.actionError.set(error.status === 403 ? 'Maker-checker control prevented this action. The requester cannot approve or reject their own request.' : error.status === 409 ? 'This request has already been decided. Refresh the relationship to see the latest status.' : 'The request decision could not be saved. Please try again.');
        this.busyRequestId.set('');
      }
    });
  }

  private enumLabel(value: string | number, labels: string[]): string {
    return typeof value === 'number' ? labels[value] ?? 'Unknown' : value;
  }
}
