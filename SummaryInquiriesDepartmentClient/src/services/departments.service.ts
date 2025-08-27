import { Injectable } from '@angular/core';
import { Department } from '../classes/department';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class DepartmentsService {

  baseUrl: string = 'http://localhost:4471/api/departments';
  departments: Department[] = [];

  constructor(public http: HttpClient) { }

  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(`${this.baseUrl}`);
  }
}
