import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Login } from './pages/login/login.component';
import { RequestList } from './pages/request-list/request-list.component';
import { authGuard } from './core/auth-guard';
import { RequestDetail } from './pages/request-detail/request-detail.component';
import { NewRequest } from './pages/new-request/new-request.component';

const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'requests', component: RequestList, canActivate: [authGuard] },
  { path: 'requests/new', component: NewRequest, canActivate: [authGuard], data: { roles: ['Requester'] } },
  { path: 'requests/:id', component: RequestDetail, canActivate: [authGuard] },
  { path: '', redirectTo: 'requests', pathMatch: 'full' },
  { path: '**', redirectTo: 'requests' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
