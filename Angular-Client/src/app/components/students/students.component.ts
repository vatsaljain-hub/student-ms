import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StudentService } from '../../services/student.service';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { Student, StudentCreateRequest } from '../../models/api.models';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './students.component.html',
  styleUrls: ['./students.component.css']
})
export class StudentsComponent implements OnInit {
  students: Student[] = [];
  loading = false;
  error = '';
  success = '';
  showForm = false;

  // Form data
  formData: StudentCreateRequest = {
    name: '',
    email: '',
    age: 0,
    course: ''
  };

  editingId: number | null = null;

  constructor(
    private studentService: StudentService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.loading = true;
    this.error = '';
    this.success = '';

    this.studentService.getStudents().subscribe({
      next: (response) => {
        this.loading = false;
        if (response.data) {
          this.students = response.data;
        }
        this.success = 'Students loaded successfully';
        setTimeout(() => (this.success = ''), 3000);
      },
      error: (error) => {
        this.loading = false;
        this.error = error.error?.message || 'Failed to load students';
        console.error('Error loading students:', error);
      }
    });
  }

  toggleForm(): void {
    this.showForm = !this.showForm;
    if (!this.showForm) {
      this.resetForm();
    }
  }

  saveStudent(): void {
    if (!this.formData.name || !this.formData.email || this.formData.age <= 0 || !this.formData.course) {
      this.error = 'Please fill in all fields (Age must be greater than 0)';
      return;
    }

    this.loading = true;
    this.error = '';

    if (this.editingId) {
      const updateRequest = { ...this.formData, id: this.editingId };
      this.studentService.updateStudent(this.editingId, updateRequest).subscribe({
        next: () => {
          this.loading = false;
          this.success = 'Student updated successfully';
          this.resetForm();
          this.showForm = false;
          this.loadStudents();
          setTimeout(() => (this.success = ''), 3000);
        },
        error: (error) => {
          this.loading = false;
          this.error = error.error?.message || 'Failed to update student';
        }
      });
    } else {
      this.studentService.createStudent(this.formData).subscribe({
        next: () => {
          this.loading = false;
          this.success = 'Student created successfully';
          this.resetForm();
          this.showForm = false;
          this.loadStudents();
          setTimeout(() => (this.success = ''), 3000);
        },
        error: (error) => {
          this.loading = false;
          this.error = error.error?.message || 'Failed to create student';
        }
      });
    }
  }

  editStudent(student: Student): void {
    this.editingId = student.id;
    this.formData = {
      name: student.name,
      email: student.email,
      age: student.age,
      course: student.course
    };
    this.showForm = true;
  }

  deleteStudent(id: number): void {
    if (confirm('Are you sure you want to delete this student?')) {
      this.loading = true;
      this.error = '';

      this.studentService.deleteStudent(id).subscribe({
        next: () => {
          this.loading = false;
          this.success = 'Student deleted successfully';
          this.loadStudents();
          setTimeout(() => (this.success = ''), 3000);
        },
        error: (error) => {
          this.loading = false;
          this.error = error.error?.message || 'Failed to delete student';
        }
      });
    }
  }

  resetForm(): void {
    this.formData = {
      name: '',
      email: '',
      age: 0,
      course: ''
    };
    this.editingId = null;
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
