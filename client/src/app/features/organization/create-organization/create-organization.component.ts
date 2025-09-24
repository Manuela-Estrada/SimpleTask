import { NgFor, NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MainLayoutComponent } from "../../../shared/layouts/main-layout/main-layout.component";

interface Collaborator {
  email: string;
  role: string;
}

@Component({
  selector: 'app-create-organization',
  standalone: true,
  imports: [NgFor, NgIf, MainLayoutComponent, ReactiveFormsModule],
  templateUrl: './create-organization.component.html',
  styleUrls: ['./create-organization.component.scss']
})
export class CreateOrganizationComponent {
  orgForm: FormGroup;
  collaborators: Collaborator[] = [];

  roles = ['Owner', 'Admin', 'Member'];

  isPersonal = false; // si quieres probar modo personal

  constructor(private fb: FormBuilder) {
    this.orgForm = this.fb.group({
      name: ['', Validators.required],
      collaboratorEmail: [''],
      role: ['']
    });
  }

  addCollaborator() {
    const email = this.orgForm.value.collaboratorEmail;
    const role = this.orgForm.value.role;

    if (email && role) {
      this.collaborators.push({ email, role });
      this.orgForm.patchValue({ collaboratorEmail: '', role: '' });
    }
  }

  createOrganization() {
    const orgData = {
      name: this.orgForm.value.name,
      collaborators: this.collaborators,
      type: this.isPersonal ? 'personal' : 'collaborative'
    };
    console.log('Organization created:', orgData);
  }
}
