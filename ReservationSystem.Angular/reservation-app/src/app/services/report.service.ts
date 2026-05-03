import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ReportService {
  private api = environment.apiUrl + '/report';

  constructor(private http: HttpClient) {}

  getReport(resourceId: number, from: string, to: string) {
    return this.http.get(`${this.api}?resourceId=${resourceId}&from=${from}&to=${to}`);
  }
}
