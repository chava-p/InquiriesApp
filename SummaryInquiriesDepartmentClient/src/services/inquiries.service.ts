import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Inquiry } from '../classes/inquiry';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class InquiriesService {

  baseUrl: string = 'http://localhost:4471/api/inquiries';

  constructor(public http: HttpClient) { }

  AddInquiry(inquiry: Inquiry): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}`, inquiry);
  }
}
