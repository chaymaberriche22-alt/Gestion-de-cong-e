import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { Employee, EmployeeCreateRequest } from '../models';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  constructor(private http: HttpClient) { }

  getEmployees(): Observable<Employee[]> {
    return this.http.get<Employee[]>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.employees}`)
      .pipe(
        map(employees => employees.map(emp => ({
          ...emp,
          hireDate: new Date(emp.hireDate)
        }))),
        catchError(error => {
          console.error('Error fetching employees:', error);
          return throwError(() => new Error('Erreur lors de la récupération des employés'));
        })
      );
  }

  getEmployeeById(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.employees}/${id}`)
      .pipe(
        map(emp => ({
          ...emp,
          hireDate: new Date(emp.hireDate)
        })),
        catchError(error => {
          console.error('Error fetching employee:', error);
          return throwError(() => new Error('Employé non trouvé'));
        })
      );
  }

  createEmployee(employeeData: EmployeeCreateRequest): Observable<Employee> {
    return this.http.post<Employee>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.employees}`, employeeData)
      .pipe(
        map(emp => ({
          ...emp,
          hireDate: new Date(emp.hireDate)
        })),
        catchError(error => {
          console.error('Error creating employee:', error);
          const errorMessage = error.error?.message || 'Erreur lors de la création de l\'employé';
          return throwError(() => new Error(errorMessage));
        })
      );
  }

  updateEmployee(id: number, employeeData: Partial<Employee>): Observable<Employee> {
    return this.http.put<Employee>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.employees}/${id}`, employeeData)
      .pipe(
        map(emp => ({
          ...emp,
          hireDate: new Date(emp.hireDate)
        })),
        catchError(error => {
          console.error('Error updating employee:', error);
          const errorMessage = error.error?.message || 'Erreur lors de la mise à jour de l\'employé';
          return throwError(() => new Error(errorMessage));
        })
      );
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.employees}/${id}`)
      .pipe(
        catchError(error => {
          console.error('Error deleting employee:', error);
          return throwError(() => new Error('Erreur lors de la suppression de l\'employé'));
        })
      );
  }
}
