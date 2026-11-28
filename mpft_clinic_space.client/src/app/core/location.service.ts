import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { LocationItem, ResultModel } from './models';

@Injectable({ providedIn: 'root' })
export class LocationService {
  private readonly baseUrl = '/api/Location';

  constructor(private http: HttpClient) {}

  getRegions(): Observable<ResultModel<LocationItem[]>> {
    return this.http.get<ResultModel<LocationItem[]>>(`${this.baseUrl}/GetRegionList`);
  }

  getSites(regionId: number): Observable<ResultModel<LocationItem[]>> {
    return this.http.get<ResultModel<LocationItem[]>>(`${this.baseUrl}/GetSiteList/${regionId}`);
  }

  getBuildings(siteId: number): Observable<ResultModel<LocationItem[]>> {
    return this.http.get<ResultModel<LocationItem[]>>(`${this.baseUrl}/GetBuildingList/${siteId}`);
  }
}