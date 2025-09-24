import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SidebarComponent } from "../../../shared/components/sidebar/sidebar.component";

@Component({
  selector: 'app-startup-dashboard',
  standalone: true,
  imports: [CommonModule, SidebarComponent],
  templateUrl: './startup-dashboard.component.html',
  styleUrls: ['./startup-dashboard.component.scss']
})
export class StartupDashboardComponent {
  onCreateCollab() {
    console.log('Create collaborative organization clicked');
    // Aquí navegas al formulario de creación de organización colaborativa
  }

  onCreatePersonal() {
    console.log('Create personal organization clicked');
    // Aquí navegas al formulario de creación de organización personal
  }
}
