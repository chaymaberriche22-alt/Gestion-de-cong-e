import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Observable } from 'rxjs';
import { Employee, LeaveType, LeaveRequestCreateRequest } from '../../models';
import { EmployeeService, LeaveRequestService, AuthService } from '../../services';

@Component({
  selector: 'app-leave-request',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './leave-request.html',
  styleUrl: './leave-request.scss'
})
export class LeaveRequestComponent implements OnInit {
  leaveRequestForm!: FormGroup;
  employees$!: Observable<Employee[]>;
  leaveTypes = Object.values(LeaveType);
  isSubmitting = false;
  isAdmin = false;
  currentEmployeeId?: number;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
    private leaveRequestService: LeaveRequestService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.isAdmin = this.authService.isAdmin();
    const currentUser = this.authService.getCurrentUser();
    this.currentEmployeeId = currentUser?.employeeId;
    
    if (this.isAdmin) {
      this.employees$ = this.employeeService.getEmployees();
    }
    
    this.initializeForm();
  }

  private initializeForm(): void {
    const formControls: any = {
      leaveType: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required],
      reason: ['', [Validators.required, Validators.minLength(10)]]
    };

    if (this.isAdmin) {
      formControls.employeeId = ['', Validators.required];
    }

    this.leaveRequestForm = this.fb.group(formControls);
    
    // Si employé, définir automatiquement son ID
    if (!this.isAdmin && this.currentEmployeeId) {
      this.leaveRequestForm.patchValue({ employeeId: this.currentEmployeeId });
    }

    // Validation personnalisée pour les dates
    this.leaveRequestForm.get('endDate')?.setValidators([
      Validators.required,
      this.endDateValidator.bind(this)
    ]);
  }

  private endDateValidator(control: any) {
    if (!control.value || !this.leaveRequestForm?.get('startDate')?.value) {
      return null;
    }

    const startDate = new Date(this.leaveRequestForm.get('startDate')?.value);
    const endDate = new Date(control.value);

    if (endDate < startDate) {
      return { endDateBeforeStart: true };
    }

    return null;
  }

  onSubmit(): void {
    if (this.leaveRequestForm.valid && !this.isSubmitting) {
      this.isSubmitting = true;
      
      const formData = this.leaveRequestForm.value;
      const requestData: LeaveRequestCreateRequest = {
        employeeId: this.isAdmin ? parseInt(formData.employeeId) : (this.currentEmployeeId || 0),
        leaveType: formData.leaveType,
        startDate: new Date(formData.startDate),
        endDate: new Date(formData.endDate),
        reason: formData.reason
      };

      this.leaveRequestService.createLeaveRequest(requestData).subscribe({
        next: () => {
          const destination = this.isAdmin ? '/dashboard' : '/leave-list';
          this.router.navigate([destination]);
        },
        error: (error) => {
          console.error('Erreur lors de la création de la demande:', error);
          this.isSubmitting = false;
        }
      });
    }
  }

  getLeaveTypeLabel(type: LeaveType): string {
    const labels: { [key in LeaveType]: string } = {
      [LeaveType.ANNUAL]: 'Congé annuel',
      [LeaveType.SICK]: 'Congé maladie',
      [LeaveType.PERSONAL]: 'Congé personnel',
      [LeaveType.MATERNITY]: 'Congé maternité',
      [LeaveType.PATERNITY]: 'Congé paternité',
      [LeaveType.EMERGENCY]: 'Congé d\'urgence'
    };
    return labels[type];
  }

  calculateDays(): number {
    const startDate = this.leaveRequestForm.get('startDate')?.value;
    const endDate = this.leaveRequestForm.get('endDate')?.value;
    
    if (startDate && endDate) {
      const start = new Date(startDate);
      const end = new Date(endDate);
      const timeDiff = end.getTime() - start.getTime();
      return Math.ceil(timeDiff / (1000 * 3600 * 24)) + 1;
    }
    
    return 0;
  }
}
