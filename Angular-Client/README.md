# 🚀 Angular Student Management Client - Setup Guide

## **📋 Overview**

This is a complete Angular 18 frontend application designed to test and interact with your Student Management System API (.NET 10).

### **Features:**
✅ User authentication with JWT
✅ Student CRUD operations (Create, Read, Update, Delete)
✅ Beautiful, responsive UI
✅ HTTP interceptor for automatic JWT token injection
✅ Error handling and loading states
✅ Standalone components (Angular 18+)

---

## **🛠️ Prerequisites**

Before starting, ensure you have:
- **Node.js** v18 or higher ([Download](https://nodejs.org/))
- **Angular CLI** v18 ([Install globally](https://angular.io/guide/setup-local))
- **Your .NET API** running on `http://localhost:5174`

### **Install Node.js:**
```bash
# Check if Node.js is installed
node --version
npm --version
```

### **Install Angular CLI:**
```bash
npm install -g @angular/cli@latest
```

---

## **📦 Setup Instructions**

### **Step 1: Navigate to the Angular project folder**
```bash
cd Angular-Client
```

### **Step 2: Install dependencies**
```bash
npm install
```

This will install all required packages from `package.json`

### **Step 3: Start the development server**
```bash
ng serve
# or
npm start
```

The application will be available at: **`http://localhost:4200`**

---

## **🌐 API Configuration**

The API URL is configured in: `src/environments/environment.ts`

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5174/api'
};
```

If your .NET API is running on a different port, update the `apiUrl` accordingly.

---

## **🔐 Authentication**

### **Default Test Credentials**

The application includes demo login credentials displayed on the login page:

```
Email: admin@example.com
Password: password123
```

**Note:** These credentials must exist in your .NET API database. If they don't, create them first or use your own credentials.

### **How JWT Works:**
1. User logs in with email and password
2. API returns a JWT token
3. Token is stored in `localStorage`
4. JWT Interceptor automatically adds the token to all API requests
5. Token is included in the `Authorization` header: `Bearer <token>`

---

## **📱 Application Features**

### **Login Page**
- Beautiful gradient background
- Email and password inputs
- Error messages
- Demo credentials display
- Responsive design

### **Students Dashboard**
- View all students in a grid layout
- Add new student (form opens)
- Edit existing student
- Delete student (with confirmation)
- Refresh student list
- Logout functionality
- Success/error notifications

---

## **📂 Project Structure**

```
Angular-Client/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   ├── login/
│   │   │   │   ├── login.component.ts
│   │   │   │   ├── login.component.html
│   │   │   │   └── login.component.css
│   │   │   └── students/
│   │   │       ├── students.component.ts
│   │   │       ├── students.component.html
│   │   │       └── students.component.css
│   │   ├── services/
│   │   │   ├── auth.service.ts
│   │   │   └── student.service.ts
│   │   ├── guards/
│   │   │   └── auth.guard.ts
│   │   ├── interceptors/
│   │   │   └── jwt.interceptor.ts
│   │   ├── models/
│   │   │   └── api.models.ts
│   │   ├── app.routes.ts
│   │   └── app.component.ts
│   ├── environments/
│   │   ├── environment.ts (Development)
│   │   └── environment.prod.ts (Production)
│   ├── main.ts
│   └── index.html
├── angular.json
├── tsconfig.json
├── package.json
└── README.md
```

---

## **🧩 Key Components**

### **1. AuthService** (`services/auth.service.ts`)
Handles user authentication:
- `login(credentials)` - Authenticates user and stores JWT token
- `logout()` - Clears token and logs out user
- `getToken()` - Retrieves stored JWT token
- `isAuthenticated()` - Checks if user is logged in

### **2. StudentService** (`services/student.service.ts`)
Manages student API calls:
- `getStudents()` - Fetch all students
- `getStudent(id)` - Fetch single student
- `createStudent(data)` - Create new student
- `updateStudent(id, data)` - Update existing student
- `deleteStudent(id)` - Delete student

### **3. JwtInterceptor** (`interceptors/jwt.interceptor.ts`)
Automatically adds JWT token to requests:
- Intercepts all HTTP requests
- Adds `Authorization: Bearer <token>` header
- Handles 401 errors and redirects to login

### **4. AuthGuard** (`guards/auth.guard.ts`)
Protects routes that require authentication:
- Checks if user is logged in
- Redirects to login if not authenticated

---

## **🎯 Usage Examples**

### **Login:**
1. Open `http://localhost:4200`
2. Enter email: `admin@example.com`
3. Enter password: `password123`
4. Click "Login"
5. You'll be redirected to the Students page

### **Create Student:**
1. Click "Add New Student"
2. Fill in Name, Email, Phone
3. Click "Save"
4. Student will appear in the list

### **Edit Student:**
1. Click "Edit" button on any student card
2. Update the fields
3. Click "Save"

### **Delete Student:**
1. Click "Delete" button on any student card
2. Confirm the deletion
3. Student will be removed from the list

### **Logout:**
1. Click "Logout" button in the header
2. You'll be redirected to the login page

---

## **🐛 Troubleshooting**

### **Issue: "Can't reach API" or "Connection refused"**
**Solution:** Ensure your .NET API is running on `http://localhost:5174`
```bash
# In your .NET project terminal
dotnet run
```

### **Issue: CORS error**
**Solution:** Your .NET API must allow requests from `http://localhost:4200`

Add this to your `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors("AllowAngular");
```

### **Issue: Login fails with 401 Unauthorized**
**Solution:** Check that your credentials are correct and user exists in the database

### **Issue: "port 4200 is already in use"**
**Solution:** Run on a different port
```bash
ng serve --port 4300
```

---

## **📦 Build for Production**

To build the application for production:
```bash
ng build --configuration production
```

Output will be in `dist/student-management-client/`

---

## **🔗 API Endpoints Used**

| Method | Endpoint | Purpose |
|--------|----------|---------|
| POST | `/api/auth/login` | User authentication |
| GET | `/api/students` | Get all students |
| GET | `/api/students/{id}` | Get single student |
| POST | `/api/students` | Create student |
| PUT | `/api/students/{id}` | Update student |
| DELETE | `/api/students/{id}` | Delete student |

---

## **📝 Environment Configuration**

### **Development** (`environment.ts`)
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5174/api'
};
```

### **Production** (`environment.prod.ts`)
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://yourdomain.com/api'
};
```

---

## **🚀 Running Both Applications**

### **Terminal 1: Run .NET API**
```bash
cd Student-management-system
dotnet run
```
The API will be available at: `http://localhost:5174`

### **Terminal 2: Run Angular Client**
```bash
cd Angular-Client
npm start
```
The client will be available at: `http://localhost:4200`

---

## **💾 Storing Angular Project**

Place the `Angular-Client` folder in your project root:
```
student-ms/
├── Student-management-system/  (Your .NET API)
└── Angular-Client/  (This Angular app)
```

---

## **📚 Angular Resources**

- [Angular Documentation](https://angular.io/docs)
- [Angular CLI Guide](https://angular.io/cli)
- [RxJS Documentation](https://rxjs.dev/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)

---

## **✨ Features Included**

✅ **Standalone Components** - Modern Angular 18 architecture
✅ **Reactive Forms** - Form handling with validation
✅ **HTTP Interceptor** - Automatic JWT token injection
✅ **Route Guards** - Protected routes
✅ **Error Handling** - Global error management
✅ **Responsive Design** - Mobile and desktop friendly
✅ **Loading States** - User feedback during operations
✅ **Toast Notifications** - Success/error messages
✅ **Card Layout** - Beautiful student cards
✅ **CRUD Operations** - Full functionality

---

## **🎉 You're Ready!**

Your Angular application is now ready to test your Student Management API!

1. **Start the .NET API:** `dotnet run`
2. **Start Angular app:** `npm start`
3. **Open browser:** `http://localhost:4200`
4. **Login and test!**

---

**Last Updated:** December 2024
**Angular Version:** 18
**.NET Version:** 10
