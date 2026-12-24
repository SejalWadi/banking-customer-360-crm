import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  template: `
    <main class="login-page">
      <section class="login-story">
        <div class="brand-mark">N</div>
        <div class="story-copy">
          <span class="eyebrow">NORTHSTAR BANK · RELATIONSHIP DESK</span>
          <h1>Every relationship,<br /><em>in focus.</em></h1>
          <p>One clear view of the people, accounts, and moments that matter.</p>
        </div>
        <div class="story-foot"><span class="story-dot"></span> Secure workspace · Internal use only</div>
      </section>
      <section class="login-panel">
        <div class="login-card">
          <div class="mobile-brand"><span class="brand-mark small">N</span><span>Northstar <b>360</b></span></div>
          <span class="eyebrow muted">WELCOME BACK</span>
          <h2>Sign in to your desk</h2>
          <p class="login-subtitle">Use your team credentials to continue.</p>
          <form (ngSubmit)="submit()" #loginForm="ngForm">
            <label for="username">Username</label>
            <input id="username" name="username" [(ngModel)]="username" autocomplete="username" required placeholder="Your username" />
            <label for="password">Password</label>
            <input id="password" name="password" [(ngModel)]="password" type="password" autocomplete="current-password" required placeholder="Your password" />
            @if (error()) { <div class="form-error" role="alert">{{ error() }}</div> }
            <button class="sign-in" type="submit" [disabled]="loginForm.invalid || loading()">
              {{ loading() ? 'Signing in…' : 'Sign in' }} <span aria-hidden="true">↗</span>
            </button>
          </form>
          <div class="demo-hint"><span class="hint-icon">i</span><span><b>Demo access</b><br />Username: demo &nbsp;·&nbsp; Password: ChangeMe123!</span></div>
          <div class="login-legal">Protected access <span>·</span> Customer data is confidential</div>
        </div>
      </section>
    </main>
  `,
  styles: [`
    :host { display:block; min-height:100vh; color:#172d29; }
    .login-page { min-height:100vh; display:grid; grid-template-columns:minmax(380px, 1fr) minmax(420px, .92fr); background:#f7f8f5; }
    .login-story { position:relative; overflow:hidden; padding:42px 8.5%; display:flex; flex-direction:column; justify-content:space-between; color:#f7f8f3; background:radial-gradient(ellipse at 82% 18%,rgba(198,166,105,.24),transparent 30%),radial-gradient(ellipse at 12% 90%,rgba(77,130,113,.23),transparent 38%),#173b34; }
    .login-story:after { content:""; position:absolute; width:440px;height:440px;border:1px solid rgba(255,255,255,.09);border-radius:50%;right:-150px;bottom:-200px;box-shadow:0 0 0 45px rgba(255,255,255,.025),0 0 0 90px rgba(255,255,255,.02); }
    .brand-mark { width:42px;height:42px;display:grid;place-items:center;border:1px solid rgba(255,255,255,.35);border-radius:13px;font:700 20px Georgia,serif;color:#e5c992; }
    .story-copy { position:relative; z-index:1; max-width:540px; margin:-20px 0 0; }
    .eyebrow { font-size:10px;letter-spacing:.18em;font-weight:700;color:#d4bd8d; }
    h1 { font:400 clamp(44px,5vw,68px)/1.07 Georgia,'Times New Roman',serif;letter-spacing:-.04em;margin:28px 0 22px; }
    h1 em { color:#dfc795;font-weight:400; }
    .story-copy p { max-width:360px;color:rgba(248,249,245,.72);font-size:15px;line-height:1.75; }
    .story-foot { display:flex;align-items:center;gap:10px;font-size:11px;color:rgba(248,249,245,.62);letter-spacing:.04em; }
    .story-dot { width:7px;height:7px;border-radius:50%;background:#a9c5a7;box-shadow:0 0 0 4px rgba(169,197,167,.15); }
    .login-panel { display:grid;place-items:center;padding:40px 8%; }
    .login-card { width:min(100%,390px); }
    .mobile-brand { display:none;align-items:center;gap:11px;margin-bottom:45px;font-size:15px; }
    .brand-mark.small { width:34px;height:34px;background:#173b34;font-size:16px; }
    .mobile-brand b { color:#b18d53; }
    .muted { color:#778580; }
    h2 { font:400 32px/1.2 Georgia,'Times New Roman',serif;letter-spacing:-.035em;margin:13px 0 8px; }
    .login-subtitle { margin:0 0 31px;color:#78837f;font-size:13px; }
    form { display:grid; }
    label { margin:0 0 8px;font-size:11px;font-weight:700;color:#394a45; }
    input { height:47px;border:1px solid #dfe4dd;border-radius:7px;background:#fff;padding:0 14px;margin-bottom:20px;font:13px inherit;color:#1b332d;outline:none;transition:border-color .15s,box-shadow .15s; }
    input:focus { border-color:#698e7e;box-shadow:0 0 0 3px rgba(105,142,126,.13); }
    input::placeholder { color:#aab2ad; }
    .sign-in { height:48px;margin-top:3px;border:0;border-radius:7px;background:#1a493e;color:#fff;font-size:12px;font-weight:700;letter-spacing:.025em;cursor:pointer;display:flex;align-items:center;justify-content:center;gap:12px;transition:background .15s; }
    .sign-in:hover:not(:disabled) { background:#236153; }
    .sign-in:disabled { opacity:.62;cursor:not-allowed; }
    .sign-in span { font-size:16px;font-weight:400; }
    .form-error { color:#a13b36;background:#fbefed;border:1px solid #f1d4d1;border-radius:6px;padding:10px 12px;font-size:12px;margin:-5px 0 15px; }
    .demo-hint { display:flex;gap:11px;margin-top:22px;padding:13px;background:#f0f3ec;border-radius:7px;color:#65716c;font-size:11px;line-height:1.65; }
    .demo-hint b { color:#394a45; }
    .hint-icon { flex:none;width:17px;height:17px;border-radius:50%;display:grid;place-items:center;background:#dce7dc;color:#496f5c;font:700 11px Georgia,serif; }
    .login-legal { margin-top:42px;text-align:center;color:#a0a9a4;font-size:10px;letter-spacing:.025em; }
    .login-legal span { padding:0 7px;color:#c6a96d; }
    @media(max-width:760px) { .login-page{grid-template-columns:1fr}.login-story{display:none}.login-panel{min-height:100vh;padding:32px 24px}.mobile-brand{display:flex}.login-legal{margin-top:32px} }
  `]
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  username = 'demo';
  password = 'ChangeMe123!';
  loading = signal(false);
  error = signal('');

  submit(): void {
    this.error.set('');
    this.loading.set(true);
    this.auth.login(this.username, this.password).subscribe({
      next: () => void this.router.navigate(['/customers']),
      error: () => {
        this.error.set('We couldn’t verify those details. Please try again.');
        this.loading.set(false);
      }
    });
  }
}
