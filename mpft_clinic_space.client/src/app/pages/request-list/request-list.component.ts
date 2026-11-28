import { Component, inject, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { RequestService } from '../../core/request.service';
import { AuthService } from '../../core/auth.service';
import { RequestSummary } from '../../core/models';

@Component({
  selector: 'app-request-list',
  standalone: false,
  styleUrl: './request-list.component.css',
  templateUrl: './request-list.component.html',
})
export class RequestList implements OnInit {
  requests = signal<RequestSummary[]>([]);
  isAdmin = signal(false);
  loading = signal(true);
  errorMessage = signal('');

  private authService = inject(AuthService)
  private requestService = inject(RequestService)
  constructor() { }

  ngOnInit(): void {
    this.isAdmin.set(this.authService.getCurrentUser()?.role === 'Admin');

    this.requestService.getRequestList().subscribe({
      next: (res) => {
        this.requests.set(res.data ?? []);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.message ?? 'Unable to load requests. Please try again.');
        this.loading.set(false);
      },
    });
  }
}