import { Component, OnInit, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink],
  template: `
    @if (workspace()) {
      <div class="workspace-shell">
        <aside class="sidebar">
          <a class="brand" routerLink="/customers"><span class="brand-mark">N</span><span class="brand-name">Northstar <b>360</b><small>RELATIONSHIP DESK</small></span></a>
          <div class="nav-label">WORKSPACE</div>
          <a class="nav-item active" routerLink="/customers"><span class="nav-icon">◫</span> Customer directory <span class="nav-arrow">›</span></a>
          <div class="sidebar-divider"></div>
          <div class="nav-label">YOUR VIEW</div>
          <div class="sidebar-insight"><span class="insight-symbol">✦</span><div><b>Customer 360</b><small>Relationships in focus</small></div></div>
          <div class="sidebar-bottom"><span class="secure-icon">◈</span><span>Secure internal workspace</span></div>
        </aside>
        <main class="main-area">
          <header class="topbar"><div class="breadcrumb"><span>Northstar</span><b>/</b><span>Relationship desk</span></div><div class="topbar-right"><span class="environment-tag"><i></i> DEMO WORKSPACE</span><div class="user-chip"><span class="user-avatar">{{ initials() }}</span><span class="user-label">{{ auth.username || 'Team member' }}<small>Relationship manager</small></span></div><button class="logout-button" type="button" title="Sign out" (click)="logout()">↪</button></div></header>
          <div class="page-container"><router-outlet /></div>
          <footer class="app-footer"><span>Northstar 360 <b>·</b> Relationship intelligence</span><span>Internal use only</span></footer>
        </main>
      </div>
    } @else {
      <router-outlet />
    }
  `,
  styles: [`
    :host{display:block;min-height:100vh}.workspace-shell{min-height:100vh;background:#f7f8f5;color:#243b32}.sidebar{position:fixed;inset:0 auto 0 0;width:220px;padding:24px 15px 16px;background:#173b34;color:#f5f6ef;display:flex;flex-direction:column;z-index:5}.brand{display:flex;align-items:center;gap:11px;padding:0 10px 29px;color:inherit;text-decoration:none}.brand-mark{width:35px;height:35px;display:grid;place-items:center;border:1px solid rgba(255,255,255,.32);border-radius:11px;color:#e4c990;font:700 17px Georgia,serif}.brand-name{font:500 14px Georgia,serif;letter-spacing:.01em}.brand-name b{color:#d4bb87;font-weight:400}.brand-name small{display:block;margin-top:4px;color:rgba(255,255,255,.48);font:700 7px Arial,sans-serif;letter-spacing:.17em}.nav-label{padding:10px 11px;color:rgba(255,255,255,.43);font-size:8px;font-weight:700;letter-spacing:.15em}.nav-item{height:39px;display:flex;align-items:center;gap:10px;padding:0 10px;border-radius:6px;color:rgba(255,255,255,.68);text-decoration:none;font-size:10px}.nav-item.active{background:rgba(255,255,255,.11);color:#fff}.nav-icon{font-size:15px;color:#dcc187}.nav-arrow{margin-left:auto;color:#d9c18e;font-size:16px}.sidebar-divider{height:1px;margin:17px 9px 10px;background:rgba(255,255,255,.1)}.sidebar-insight{display:flex;align-items:center;gap:10px;padding:9px 11px}.insight-symbol{width:25px;height:25px;display:grid;place-items:center;border-radius:7px;background:rgba(218,194,139,.14);color:#d6bd88;font-size:12px}.sidebar-insight b{display:block;color:rgba(255,255,255,.86);font-size:9px;font-weight:600}.sidebar-insight small{display:block;margin-top:4px;color:rgba(255,255,255,.45);font-size:8px}.sidebar-bottom{margin-top:auto;display:flex;align-items:center;gap:8px;padding:12px 10px;border-top:1px solid rgba(255,255,255,.1);color:rgba(255,255,255,.47);font-size:8px}.secure-icon{color:#afc5a5}.main-area{min-height:100vh;margin-left:220px;display:flex;flex-direction:column}.topbar{height:57px;flex:none;display:flex;align-items:center;justify-content:space-between;padding:0 32px;background:#fff;border-bottom:1px solid #e9ece6}.breadcrumb{display:flex;align-items:center;gap:9px;color:#98a39c;font-size:9px}.breadcrumb b{color:#d1d7d0;font-weight:400}.breadcrumb span:last-child{color:#52665a}.topbar-right{display:flex;align-items:center;gap:16px}.environment-tag{display:flex;align-items:center;gap:6px;color:#8c978f;font-size:7px;letter-spacing:.12em;font-weight:700}.environment-tag i{width:6px;height:6px;border-radius:50%;background:#7ca486}.user-chip{display:flex;align-items:center;gap:8px;padding-left:14px;border-left:1px solid #edf0ea}.user-avatar{width:28px;height:28px;display:grid;place-items:center;border-radius:50%;background:#e8eee6;color:#4b6d59;font:600 9px Georgia,serif}.user-label{color:#465b4d;font-size:9px}.user-label small{display:block;margin-top:3px;color:#9aa49c;font-size:7px}.logout-button{width:27px;height:27px;border:1px solid #e7ebe4;border-radius:50%;background:#fff;color:#718278;font-size:14px;cursor:pointer}.logout-button:hover{background:#f3f5ef;color:#274c3f}.page-container{width:min(1180px,100%);margin:0 auto;padding:24px 32px 16px;flex:1}.app-footer{display:flex;justify-content:space-between;padding:12px 32px;border-top:1px solid #eaede6;color:#a1aaa3;font-size:8px;letter-spacing:.02em}.app-footer b{padding:0 3px;color:#c0a76e}@media(max-width:850px){.sidebar{width:64px;padding:19px 8px 12px}.brand{justify-content:center;padding:0 0 27px}.brand-name,.nav-label,.nav-item:not(.active){display:none}.nav-item.active{justify-content:center;padding:0;font-size:0}.nav-item.active .nav-icon{font-size:17px}.nav-arrow,.sidebar-divider,.sidebar-insight,.sidebar-bottom{display:none}.main-area{margin-left:64px}.page-container{padding:20px 20px 15px}.topbar{padding:0 20px}.app-footer{padding:12px 20px}}@media(max-width:560px){.sidebar{width:48px;padding-inline:5px}.brand-mark{width:31px;height:31px}.main-area{margin-left:48px}.topbar{height:50px;padding:0 12px}.breadcrumb span:first-child,.breadcrumb b{display:none}.topbar-right{gap:9px}.environment-tag{font-size:6px}.user-chip{padding-left:8px}.user-label{display:none}.page-container{padding:16px 12px}.app-footer{padding:10px 12px;font-size:7px}}
  `]
})
export class App implements OnInit {
  readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  workspace = signal(false);

  ngOnInit(): void {
    this.router.events.pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd)).subscribe(event => {
      this.workspace.set(!event.urlAfterRedirects.startsWith('/login'));
    });
  }

  initials(): string {
    return (this.auth.username ?? 'T').slice(0, 2).toUpperCase();
  }

  logout(): void {
    this.auth.logout();
    void this.router.navigate(['/login']);
  }
}
