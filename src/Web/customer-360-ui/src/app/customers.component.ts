import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BankingApiService, Customer } from './banking-api.service';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <section class="page-heading">
      <div><span class="eyebrow">RELATIONSHIPS</span><h1>Customer directory</h1><p>Find a customer and open their complete relationship view.</p></div>
      <div class="heading-note"><span class="note-dot"></span> {{ customers().length }} profiles in view</div>
    </section>

    <section class="directory-card">
      <div class="directory-tools">
        <div class="search-box"><span aria-hidden="true">⌕</span><input aria-label="Search customers" [(ngModel)]="query" (keyup.enter)="search()" placeholder="Search name, email or phone" /><button type="button" class="clear-search" (click)="clearSearch()" [hidden]="!query">×</button></div>
        <button class="search-button" type="button" (click)="search()" [disabled]="loading()">{{ loading() ? 'Searching…' : 'Search customers' }}</button>
      </div>
      @if (error()) { <div class="error-banner" role="alert">{{ error() }}</div> }
      <div class="table-scroll">
        <table>
          <thead><tr><th>Customer</th><th>Relationship</th><th>KYC status</th><th>Health score</th><th></th></tr></thead>
          <tbody>
            @for (customer of customers(); track customer.id) {
              <tr [routerLink]="['/customers', customer.id]" class="customer-row">
                <td><div class="identity"><span class="avatar">{{ initials(customer.fullName) }}</span><span><b>{{ customer.fullName }}</b><small>{{ customer.email }}</small></span></div></td>
                <td><span class="segment-tag">{{ customer.segment }}</span></td>
                <td><span class="status-pill" [class.verified]="customer.kycStatus.toLowerCase() === 'verified'">{{ customer.kycStatus }}</span></td>
                <td><div class="score-cell"><div class="score-track"><span [style.width.%]="customer.relationshipHealthScore"></span></div><b>{{ customer.relationshipHealthScore }}</b></div></td>
                <td><a class="open-link" [routerLink]="['/customers', customer.id]" aria-label="Open customer profile">↗</a></td>
              </tr>
            } @empty {
              @if (!loading()) { <tr><td colspan="5" class="empty-state"><span class="empty-icon">⌕</span><b>No customers found</b><span>Try a different name, email, or phone number.</span></td></tr> }
            }
            @if (loading()) { <tr><td colspan="5" class="loading-state">Loading customer profiles…</td></tr> }
          </tbody>
        </table>
      </div>
      <div class="table-foot"><span>Customer information is confidential</span><span>Showing {{ customers().length }} profiles</span></div>
    </section>
    <div class="directory-caption"><span>✦</span> Customer 360 brings every interaction into one thoughtful view.</div>
  `,
  styles: [`
    :host{display:block;color:#19332d}.page-heading{display:flex;align-items:flex-end;justify-content:space-between;margin:9px 0 28px}.eyebrow{font-size:10px;letter-spacing:.16em;font-weight:700;color:#9b8052}.page-heading h1{font:400 34px/1.2 Georgia,serif;letter-spacing:-.04em;margin:8px 0 7px}.page-heading p{font-size:13px;color:#7a8881;margin:0}.heading-note{display:flex;align-items:center;gap:8px;color:#78857e;font-size:11px;padding-bottom:5px}.note-dot{width:7px;height:7px;border-radius:50%;background:#76a587}.directory-card{background:#fff;border:1px solid #e8ebe4;border-radius:11px;box-shadow:0 6px 24px rgba(30,57,47,.035);overflow:hidden}.directory-tools{padding:19px 22px;display:flex;justify-content:space-between;gap:14px;border-bottom:1px solid #edf0ea}.search-box{height:40px;width:min(410px,100%);display:flex;align-items:center;gap:10px;border:1px solid #e3e8e1;border-radius:7px;padding:0 12px;color:#73847a}.search-box>span{font-size:20px;line-height:1}.search-box input{border:0;outline:0;flex:1;min-width:0;font:12px inherit;color:#243b33}.search-box input::placeholder{color:#a7b0aa}.clear-search{border:0;background:none;color:#89968f;font-size:19px;cursor:pointer}.search-button{border:0;border-radius:6px;padding:0 16px;background:#1a493e;color:#fff;font-size:11px;font-weight:700;cursor:pointer}.search-button:disabled{opacity:.6;cursor:wait}.table-scroll{overflow-x:auto}table{width:100%;border-collapse:collapse;min-width:630px}th{text-align:left;padding:13px 22px;background:#fafbf8;color:#89948c;font-size:9px;text-transform:uppercase;letter-spacing:.11em;font-weight:700}td{padding:16px 22px;border-top:1px solid #f0f2ed;font-size:12px}.customer-row{cursor:pointer;transition:background .15s}.customer-row:hover{background:#fbfcf9}.identity{display:flex;align-items:center;gap:12px}.avatar{width:36px;height:36px;border-radius:50%;display:grid;place-items:center;background:#e8eee7;color:#416656;font:600 11px Georgia,serif}.identity b{display:block;color:#243a32;font-size:12px;font-weight:650}.identity small{display:block;margin-top:4px;color:#8b9791;font-size:10px}.segment-tag{display:inline-block;padding:6px 9px;border-radius:20px;background:#f3f1e9;color:#827047;font-size:10px}.status-pill{display:inline-block;padding:5px 9px;border-radius:20px;background:#f5f0e5;color:#927242;font-size:10px}.status-pill.verified{background:#e8f2e9;color:#4f795c}.score-cell{display:flex;align-items:center;gap:10px}.score-track{height:4px;width:62px;border-radius:5px;background:#edf0ea;overflow:hidden}.score-track span{height:100%;display:block;border-radius:5px;background:#77a181}.score-cell b{font-size:11px;color:#394e44}.open-link{width:27px;height:27px;display:grid;place-items:center;border:1px solid #e6ebe3;border-radius:50%;color:#537460;text-decoration:none;font-size:13px}.empty-state{text-align:center;padding:45px 10px!important;color:#8a9690}.empty-state b,.empty-state span{display:block}.empty-state b{margin:8px 0 4px;color:#3b4e45}.empty-state>span:last-child{font-size:11px}.empty-icon{font-size:24px;color:#9ab09d}.loading-state{text-align:center;color:#75867c;padding:35px}.error-banner{margin:15px 20px 0;padding:11px 13px;border-radius:6px;background:#fcf0ee;color:#a33f37;font-size:12px}.table-foot{display:flex;justify-content:space-between;padding:13px 22px;border-top:1px solid #edf0ea;color:#9aa39d;font-size:10px}.directory-caption{display:flex;justify-content:center;align-items:center;gap:8px;margin:20px 0;color:#9aa59f;font-size:11px}.directory-caption span{color:#ba9b62}@media(max-width:650px){.page-heading{align-items:flex-start;gap:10px;flex-direction:column}.page-heading h1{font-size:29px}.directory-tools{padding:14px;flex-direction:column}.search-box{width:auto}.search-button{height:38px}.table-foot{padding:12px 14px;font-size:9px}}
  `]
})
export class CustomersComponent implements OnInit {
  private readonly api = inject(BankingApiService);
  customers = signal<Customer[]>([]);
  loading = signal(false);
  error = signal('');
  query = '';

  ngOnInit(): void { this.search(); }

  search(): void {
    this.loading.set(true);
    this.error.set('');
    this.api.getCustomers(this.query).subscribe({
      next: customers => { this.customers.set(customers); this.loading.set(false); },
      error: () => { this.error.set('Customer profiles could not be loaded. Check the gateway and try again.'); this.loading.set(false); }
    });
  }

  clearSearch(): void { this.query = ''; this.search(); }
  initials(name: string): string { return name.split(/\s+/).slice(0, 2).map(part => part[0] ?? '').join('').toUpperCase(); }
}
