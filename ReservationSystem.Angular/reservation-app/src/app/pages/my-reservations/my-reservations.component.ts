import { Component, OnInit } from '@angular/core';
import { ReservationService } from '../../services/reservation.service';
import { CommonModule } from '@angular/common';

@Component({
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-reservations.component.html'
})
export class MyReservationsComponent implements OnInit {

  reservations: any[] = [];

  constructor(private reservation: ReservationService) {}

  ngOnInit() {

    this.reservation.myReservations()
      .subscribe(res => this.reservations = res);
  }

  cancel(id: number) {

    this.reservation.cancel(id)
      .subscribe(() => {
        this.reservations =
          this.reservations.filter(x => x.id !== id);
      });
  }
}
