export interface Grade {
  gradeId: number;
  studentId: number;
  studentName: string;
  courseId: number;
  courseName: string;
  mark: number;
  letterGrade: string;
}

export interface CreateGradeDto {
  studentId: number;
  courseId: number;
  mark: number;
}
