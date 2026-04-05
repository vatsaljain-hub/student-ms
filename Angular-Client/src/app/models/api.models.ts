// Models for API communication
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  message: string;
}

export interface Student {
  id: number;
  name: string;
  email: string;
  age: number;
  course: string;
  enrollmentDate: string;
}

export interface StudentCreateRequest {
  name: string;
  email: string;
  age: number;
  course: string;
}

export interface StudentUpdateRequest {
  id: number;
  name: string;
  email: string;
  age: number;
  course: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}
