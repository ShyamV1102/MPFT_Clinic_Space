import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app.component';
import { authInterceptor } from './core/auth-interceptor';
import { ReactiveFormsModule } from '@angular/forms';
import { Login } from './pages/login/login.component';
import { RequestList } from './pages/request-list/request-list.component';
import { RequestDetail } from './pages/request-detail/request-detail.component';
import { NewRequest } from './pages/new-request/new-request.component';

@NgModule({
  declarations: [App, Login, RequestList, RequestDetail, NewRequest],
  imports: [BrowserModule, ReactiveFormsModule, AppRoutingModule],
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(withInterceptors([authInterceptor])),
  ],
  bootstrap: [App],
})
export class AppModule {}
