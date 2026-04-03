export interface Attendance {
  attendanceId: number;
  studentId: number;
  studentName: string;
  courseId: number;
  courseName: string;
  date: string;
  status: string; // "Present" | "Absent" | "Late"
}

export interface CreateAttendanceDto {
  studentId: number;
  courseId: number;
  date: string;
  status: string;
}
