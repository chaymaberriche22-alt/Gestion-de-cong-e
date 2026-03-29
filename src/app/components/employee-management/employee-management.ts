import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { Employee, EmployeeCreateRequest } from '../../models';
import { EmployeeService } from '../../services';

@Component({
  selector: 'app-employee-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './employee-management.html',
  styleUrl: './employee-management.scss'
})
export class EmployeeManagementComponent implements OnInit {
  employees$!: Observable<Employee[]>;
  employeeForm!: FormGroup;
  isAddingEmployee = false;
  isSubmitting = false;

  constructor(
    private employeeService: EmployeeService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.employees$ = this.employeeService.getEmployees();
    this.initializeForm();
  }

  private initializeForm(): void {
    this.employeeForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(2)]],
      lastName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      department: ['', Validators.required],
      position: ['', Validators.required],
      hireDate: ['', Validators.required],
      totalLeaveDays: [25, [Validators.required, Validators.min(1), Validators.max(50)]]
    });
  }

  toggleAddEmployee(): void {
    this.isAddingEmployee = !this.isAddingEmployee;
    if (!this.isAddingEmployee) {
      this.employeeForm.reset();
      this.initializeForm();
    }
  }

  onSubmit(): void {
    if (this.employeeForm.valid && !this.isSubmitting) {
      this.isSubmitting = true;
      
      const formData = this.employeeForm.value;
      const employeeData: EmployeeCreateRequest = {
        firstName: formData.firstName,
        lastName: formData.lastName,
        email: formData.email,
        department: formData.department,
        position: formData.position,
        hireDate: new Date(formData.hireDate),
        totalLeaveDays: formData.totalLeaveDays
      };

      this.employeeService.createEmployee(employeeData).subscribe({
        next: () => {
          this.isSubmitting = false;
          this.isAddingEmployee = false;
          this.employeeForm.reset();
          this.initializeForm();
          // Recharger la liste des employés
          this.employees$ = this.employeeService.getEmployees();
        },
        error: (error) => {
          console.error('Erreur lors de la création de l\'employé:', error);
          this.isSubmitting = false;
          alert(error.message || 'Erreur lors de la création de l\'employé');
        }
      });
    }
  }

  deleteEmployee(employee: Employee): void {
    if (confirm(`Êtes-vous sûr de vouloir supprimer l'employé ${employee.firstName} ${employee.lastName} ?`)) {
      this.employeeService.deleteEmployee(employee.id).subscribe({
        next: () => {
          // Recharger la liste des employés
          this.employees$ = this.employeeService.getEmployees();
        },
        error: (error) => {
          console.error('Erreur lors de la suppression:', error);
          alert(error.message || 'Erreur lors de la suppression de l\'employé');
        }
      });
    }
  }

  formatDate(date: Date): string {
    return new Date(date).toLocaleDateString('fr-FR');
  }

  getDepartments(): string[] {
    return ['IT', 'RH', 'Finance', 'Marketing', 'Ventes', 'Production', 'Qualité'];
  }
}
