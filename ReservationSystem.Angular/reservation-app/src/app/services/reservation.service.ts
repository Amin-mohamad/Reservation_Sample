import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { CreateReservationDto, ReservationDto } from '../models/reservation';

@Injectable({ providedIn: 'root' })
export class ReservationService {
  private api = environment.apiUrl + '/reservation';

  constructor(private http: HttpClient) {}

  create(dto: CreateReservationDto) {
    return this.http.post(`${this.api}`, dto);
  }

  cancel(id: number) {
    return this.http.post(`${this.api}/${id}/cancel`, {});
  }

  myReservations() {
    return this.http.get<ReservationDto[]>(`${this.api}`);
  }
}
