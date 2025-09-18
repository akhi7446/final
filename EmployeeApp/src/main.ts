import { bootstrapApplication } from '@angular/platform-browser';
import { EmployeeComponent } from './app/Components/employee.component';
import { importProvidersFrom } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

bootstrapApplication(EmployeeComponent, {
  providers: [importProvidersFrom(HttpClientModule, FormsModule)]
}).catch(err => console.error(err));
