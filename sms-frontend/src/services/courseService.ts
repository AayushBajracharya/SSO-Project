import type { Course, CreateCourseDto } from "../types/course";
import apiClient from "./tokenManagement/apiClient";

export const getCourses = async (): Promise<Course[]> =>
  (await apiClient.get<Course[]>("/course")).data;

export const addCourse = async (dto: CreateCourseDto): Promise<void> =>
  void (await apiClient.post("/course", dto));

export const updateCourse = async (
  id: number,
  dto: CreateCourseDto,
): Promise<void> => void (await apiClient.put(`/course/${id}`, dto));

export const deleteCourse = async (id: number): Promise<void> =>
  void (await apiClient.delete(`/course/${id}`));
