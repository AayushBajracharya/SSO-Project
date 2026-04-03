export interface Student {
  studentId: number;
  fullName: string;
  email: string;
  phone?: string;
  address?: string;
  enrolledAt: string;
  enrolledCourses: string[];
}

export interface CreateStudentDto {
  fullName: string;
  email: string;
  phone?: string;
  address?: string;
}
