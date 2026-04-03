export interface Course {
  courseId: number;
  courseName: string;
  courseCode: string;
  credits: number;
  description?: string;
  totalEnrolled: number;
}

export interface CreateCourseDto {
  courseName: string;
  courseCode: string;
  credits: number;
  description?: string;
}
