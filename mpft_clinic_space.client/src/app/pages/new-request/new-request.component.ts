import { Component, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { LocationService } from '../../core/location.service';
import { RequestService } from '../../core/request.service';
import { CreateRequest, LocationItem } from '../../core/models';

function notInPast(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;
  return new Date(control.value) < new Date() ? { inPast: true } : null;
}

function endAfterStart(group: AbstractControl): ValidationErrors | null {
  const start = group.get('startDateTime')?.value;
  const end = group.get('endDateTime')?.value;
  if (!start || !end) return null;
  return new Date(end) <= new Date(start) ? { endBeforeStart: true } : null;
}

@Component({
  selector: 'app-new-request',
  standalone: false,
  styleUrl: './new-request.component.css',
  templateUrl: './new-request.component.html',
})
export class NewRequest implements OnInit {
  private authService = inject(AuthService);
  private locationService = inject(LocationService);
  private requestService = inject(RequestService);
  private router = inject(Router);

  user = this.authService.getCurrentUser();

  regions = signal<LocationItem[]>([]);
  sites = signal<LocationItem[]>([]);
  buildings = signal<LocationItem[]>([]);
  submitting = signal(false);
  errorMessage = signal('');

  minDateTime = new Date(Date.now() - new Date().getTimezoneOffset() * 60000)
    .toISOString()
    .slice(0, 16);

  form = new FormGroup(
    {
      costCode: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(50)] }),
      budgetHolderName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
      budgetHolderEmail: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email, Validators.maxLength(256)] }),
      regionId: new FormControl<number | null>(null, Validators.required),
      siteId: new FormControl<number | null>({ value: null, disabled: true }, Validators.required),
      buildingId: new FormControl<number | null>({ value: null, disabled: true }, Validators.required),
      startDateTime: new FormControl('', { nonNullable: true, validators: [Validators.required, notInPast] }),
      endDateTime: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
      sinkRequired: new FormControl(false, { nonNullable: true }),
      clinicalCouchRequired: new FormControl(false, { nonNullable: true }),
      additionalRequirements: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(1000)] }),
      termsAccepted: new FormControl(false, { nonNullable: true, validators: [Validators.requiredTrue] }),
    },
    { validators: endAfterStart }
  );

  constructor() {
    this.form.controls.regionId.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe((id) => this.onRegionChange(id));

    this.form.controls.siteId.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe((id) => this.onSiteChange(id));
  }

  ngOnInit(): void {
    this.locationService.getRegions().subscribe({
      next: (res) => this.regions.set(res.data ?? []),
      error: () => this.errorMessage.set('Unable to load regions. Please refresh the page.'),
    });
  }

  private onRegionChange(regionId: number | null): void {
    this.form.controls.siteId.reset({ value: null, disabled: true });
    this.form.controls.buildingId.reset({ value: null, disabled: true });
    this.sites.set([]);
    this.buildings.set([]);

    if (regionId == null) return;

    this.locationService.getSites(regionId).subscribe({
      next: (res) => {
        this.sites.set(res.data ?? []);
        this.form.controls.siteId.enable({ emitEvent: false });
      },
      error: () => this.errorMessage.set('Unable to load sites.'),
    });
  }

  private onSiteChange(siteId: number | null): void {
    this.form.controls.buildingId.reset({ value: null, disabled: true });
    this.buildings.set([]);

    if (siteId == null) return;

    this.locationService.getBuildings(siteId).subscribe({
      next: (res) => {
        this.buildings.set(res.data ?? []);
        this.form.controls.buildingId.enable({ emitEvent: false });
      },
      error: () => this.errorMessage.set('Unable to load buildings.'),
    });
  }

  isInvalid(name: string): boolean {
    const control = this.form.get(name);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  onSubmit(): void {
    if (this.form.invalid || this.form.controls.buildingId.value == null) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const dto: CreateRequest = {
      costCode: v.costCode.trim(),
      budgetHolderName: v.budgetHolderName.trim(),
      budgetHolderEmail: v.budgetHolderEmail.trim(),
      buildingId: v.buildingId!,
      startDateTime: v.startDateTime,
      endDateTime: v.endDateTime,
      sinkRequired: v.sinkRequired,
      clinicalCouchRequired: v.clinicalCouchRequired,
      additionalRequirements: v.additionalRequirements.trim() || null,
      termsAccepted: v.termsAccepted,
    };

    this.submitting.set(true);
    this.errorMessage.set('');

    this.requestService.createRequest(dto).subscribe({
      next: () => this.router.navigate(['/requests']),
      error: (err: HttpErrorResponse) => {
        this.errorMessage.set(err.error?.message ?? 'Unable to submit your request. Please check the form and try again.');
        this.submitting.set(false);
      },
    });
  }
}