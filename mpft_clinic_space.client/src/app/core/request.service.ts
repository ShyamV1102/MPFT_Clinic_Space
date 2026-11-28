import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateRequest, RequestDetail, RequestSummary, ResultModel } from './models';

@Injectable({ providedIn: 'root' })
export class RequestService {
  private readonly baseUrl = '/api/ClinicSpaceRequest';

  constructor(private http: HttpClient) {}

  getRequestList(): Observable<ResultModel<RequestSummary[]>> {
    return this.http.get<ResultModel<RequestSummary[]>>(`${this.baseUrl}/GetRequestList`);
  }

  getRequestById(id: number): Observable<ResultModel<RequestDetail>> {
    return this.http.get<ResultModel<RequestDetail>>(`${this.baseUrl}/GetRequestById/${id}`);
  }

  createRequest(dto: CreateRequest): Observable<ResultModel<string>> {
    return this.http.post<ResultModel<string>>(`${this.baseUrl}/CreateRequest`, dto);
  }

  processRequest(id: number, status: 'Accepted' | 'Rejected'): Observable<ResultModel<string>> {
    return this.http.post<ResultModel<string>>(`${this.baseUrl}/RequestApproval`, { id, status });
  }
}