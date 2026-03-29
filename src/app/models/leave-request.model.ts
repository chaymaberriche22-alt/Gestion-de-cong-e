export enum LeaveType {
  ANNUAL = 'ANNUAL',
  SICK = 'SICK',
  PERSONAL = 'PERSONAL',
  MATERNITY = 'MATERNITY',
  PATERNITY = 'PATERNITY',
  EMERGENCY = 'EMERGENCY'
}

export enum LeaveStatus {
  PENDING = 'PENDING',
  APPROVED = 'APPROVED',
  REJECTED = 'REJECTED',
  CANCELLED = 'CANCELLED'
}

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName?: string;
  leaveType: LeaveType;
  startDate: Date;
  endDate: Date;
  daysRequested: number;
  reason: string;
  status: LeaveStatus;
  submittedDate: Date;
  approvedBy?: number;
  approverName?: string;
  approvedDate?: Date;
  rejectionReason?: string;
  comments?: string;
}

export interface LeaveRequestCreateRequest {
  employeeId: number;
  leaveType: LeaveType;
  startDate: Date;
  endDate: Date;
  reason: string;
}

export interface LeaveRequestUpdateRequest {
  status: LeaveStatus;
  rejectionReason?: string;
  comments?: string;
}
