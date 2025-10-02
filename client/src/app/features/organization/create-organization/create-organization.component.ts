import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormArray } from '@angular/forms';
import { OrganizationService } from '../../../core/services/organization.service';
import { AuthService } from '../../../core/services/auth.service';
import { Router } from '@angular/router';
import { HeaderComponent } from '../../../shared/components/header/header.component';
import { SidebarComponent } from '../../../shared/components/sidebar/sidebar.component';

interface UserInviteDTO {
  email: string;
  role: 'Owner' | 'Admin' | 'Member';
}

interface CreateCollabOrganizationCommand {
  ownerId: string;
  name: string;
  invites: UserInviteDTO[];
}

@Component({
  selector: 'app-create-organization',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HeaderComponent, SidebarComponent],
  templateUrl: './create-organization.component.html',
  styleUrls: ['./create-organization.component.scss']
})

export class CreateOrganizationComponent {
  form;
  successMessage = '';
  errorMessage = '';
  loading = false;
  router = inject(Router);

  constructor(private fb: FormBuilder, private orgService: OrganizationService, private authService: AuthService) {
    this.form = this.fb.group({
      name: ['', Validators.required],
      invites: this.fb.array([])
    });
  }

  get invites() {
    return this.form.get('invites') as FormArray;
  }

  addCollaborator() {
    const collaboratorForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      role: ['', Validators.required]
    });
    this.invites.push(collaboratorForm);
  }

  removeCollaborator(index: number) {
    this.invites.removeAt(index);
  }

  private parseBackendError(err: any): string {
    if (err.error && err.error.errors) {
      const errors = err.error.errors;
      return Object.keys(errors)
        .map(field => `${field}: ${errors[field].join(', ')}`)
        .join(' | ');
    }
    return err.error?.title || 'Unexpected error';
  }

  onSubmit() {
    if (this.form.invalid) return;

    const ownerId = this.authService.getUserId();

    if (!ownerId) {
      this.errorMessage = 'User not authenticated';
      return;
    }

    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    const payload : CreateCollabOrganizationCommand= {
      ownerId: ownerId,
      name: this.form.getRawValue().name!,
      invites: this.form.value.invites as UserInviteDTO[]
    };

    this.orgService.createCollabOrganization(payload).subscribe({
      next: (res) => {
        this.successMessage = `Organization created! ID: ${res.organizationId}`;
        this.loading = false;
        console.log('Org created:', res);
        this.router.navigate([`/org/${res.organizationId}`]);
      },
      error: (err) => {
        console.error('Error', err);
        this.errorMessage = this.parseBackendError(err);
        this.loading = false;
      }
    });
  }

  cancel() {
    this.router.navigate(['/home']);
  }
}
