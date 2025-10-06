import { Component, NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SidebarComponent } from "../../../shared/components/sidebar/sidebar.component";
import { RouterLink, RouterModule } from '@angular/router';
import { HeaderComponent } from '../../../shared/components/header/header.component';

@Component({
  selector: 'app-startup-dashboard',
  standalone: true,
  imports: [CommonModule, SidebarComponent, RouterModule, HeaderComponent],
  templateUrl: './startup-dashboard.component.html',
  styleUrls: ['./startup-dashboard.component.scss']
})
export class StartupDashboardComponent {

  onImageError(event: any) {
    console.error('Image failed to load:', event);
    console.log('Attempted path:', event.target.src);
    // Try alternative paths
    if (event.target.src.includes('./assets/')) {
      event.target.src = 'assets/images/astronaut.png';
    } else if (event.target.src.includes('assets/')) {
      event.target.src = '/assets/images/astronaut.png';
    }
  }

  onImageLoad(event: any) {
    console.log('Image loaded successfully:', event.target.src);
  }

}
