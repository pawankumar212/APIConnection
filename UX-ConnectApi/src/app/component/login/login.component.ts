import { NgIf } from '@angular/common';
import { Component, ElementRef, Injectable, QueryList, ViewChildren } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/Auth/auth.service';
import { HttpClientModule } from '@angular/common/http';
import { Router } from '@angular/router';
@Injectable({ providedIn: 'root'})

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, NgIf, HttpClientModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  ApplicationInformationForm: FormGroup;
  @ViewChildren('formInput') inputs!: QueryList<ElementRef>;
  responseModal: any = {};
  private accessToken: string | null = null;
  constructor(private fb: FormBuilder, private authservice: AuthService,private router: Router) {
    this.ApplicationInformationForm = this.fb.group({
      UserName: ['', Validators.required,],
      Password: ['', Validators.required]
    });
  }

  onFormSubmit(): void {
    debugger;
    console.log(this.ApplicationInformationForm.value);
    if (this.ApplicationInformationForm.invalid) {
      const invalidControlName = Object.keys(this.ApplicationInformationForm.controls).find(key => this.ApplicationInformationForm.get(key)?.invalid);
      if (invalidControlName) {
        const inputToFocus = this.inputs.find(el => el.nativeElement.getAttribute('formControlName') === invalidControlName); inputToFocus?.nativeElement.focus();
      }
      return;
    }
    else {     
      const credentials = { UserName: this.ApplicationInformationForm.value.UserName, Password: this.ApplicationInformationForm.value.Password };
      this.authservice.Login(credentials);
    }

  }
  get f(): any {
    return this.ApplicationInformationForm.controls;
  }
}

