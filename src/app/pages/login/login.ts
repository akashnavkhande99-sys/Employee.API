import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginObject: any = {
    email: '',
    contactno: '',
  };

  http = inject(HttpClient);

  onLogin() {
    this.http.post('http://localhost:7216/api/login', this.loginObject).subscribe(
      (response) => {
        console.log('Login successful:', response);
      },
      (error) => {
        console.error('Login failed:', error);
      },
    );
  }
}
