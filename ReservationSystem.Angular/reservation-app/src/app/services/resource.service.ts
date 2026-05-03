import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { AvailableResourceDto } from '../models/resource';
import { Observable } from 'rxjs';
import { CreateResourceDto, Resource } from '../models/resource.models';

@Injectable({ providedIn: 'root' })
export class ResourceService {
  private api = environment.apiUrl + '/resource';

  constructor(private http: HttpClient) {}

  available(start: string, end: string) {
    return this.http.get<AvailableResourceDto[]>(
      `${this.api}/available?start=${start}&end=${end}`
    );
  }
  getAll(): Observable<Resource[]> {
    return this.http.get<Resource[]>(this.api);
  }

  create(dto: CreateResourceDto): Observable<Resource> {
    return this.http.post<Resource>(this.api, dto);
  }
}
