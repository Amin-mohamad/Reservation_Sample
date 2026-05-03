import { Component } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { ReservationService } from '../../services/reservation.service';
import { CommonModule } from '@angular/common';

@Component({
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './reservation-create.component.html'
})
export class ReservationCreateComponent {

  constructor(
    private fb: FormBuilder,
    private reservation: ReservationService
  ) {}

  form = this.fb.group({
    resourceId: ['', Validators.required],
    startTime: ['', Validators.required],
    endTime: ['', Validators.required]
  });

  submit() {

    if (this.form.invalid) return;

    this.reservation.create(this.form.value as any)
      .subscribe(() => alert("Reservation created"));
  }
}
