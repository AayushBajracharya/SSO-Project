export interface Enrollment {
  enrollmentId: number;
  studentId: number;
  studentName: string;
  courseId: number;
  courseName: string;
  enrolledAt: string;
}

export interface CreateEnrollmentDto {
  studentId: number;
  courseId: number;
}
