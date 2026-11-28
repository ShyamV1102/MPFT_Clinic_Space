import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { RequestService } from '../../core/request.service';
import { AuthService } from '../../core/auth.service';
import { RequestDetail as RequestDetailModel } from '../../core/models';

@Component({
  selector: 'app-request-detail',
  standalone: false,
  styleUrl: './request-detail.component.css',
  templateUrl: './request-detail.component.html',
})
export class RequestDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private requestService = inject(RequestService);
  private authService = inject(AuthService);

  isAdmin = this.authService.getCurrentUser()?.role === 'Admin';

  request = signal<RequestDetailModel | null>(null);
  loading = signal(true);
  processing = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  private requestId = 0;

  ngOnInit(): void {
    this.requestId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(this.requestId) || this.requestId <= 0) {
      this.errorMessage.set('Request not found.');
      this.loading.set(false);
      return;
    }

    this.loadRequest();
  }

  private loadRequest(): void {
    this.requestService.getRequestById(this.requestId).subscribe({
      next: (res) => {
        this.request.set(res.data);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.message ?? 'Unable to load this request.');
        this.loading.set(false);
      },
    });
  }

  process(status: 'Accepted' | 'Rejected'): void {
    const action = status === 'Accepted' ? 'accept' : 'reject';
    if (!confirm(`Are you sure you want to ${action} request ${this.requestId}?`)) return;

    this.processing.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.requestService.processRequest(this.requestId, status).subscribe({
      next: () => {
        this.successMessage.set(`Request ${status.toLowerCase()}. The requester has been notified by email.`);
        this.processing.set(false);
        this.loadRequest();
      },
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.message ?? `Unable to ${action} this request.`);
        this.processing.set(false);
        this.loadRequest();
      },
    });
  }
}