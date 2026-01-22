import { Component } from '@angular/core';
import { AuthEndpointService } from '../../services/Authrize-endpoint/auth-endpoint.service';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink,RouterLinkActive],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {

  constructor(private authend:AuthEndpointService,private router: Router){}

ngOnInit(): void {
  debugger;
  console.log('ProfileComponent initialized');
 this.authend.getProfile();
}
  
goproduct()
{
  this.router.navigate(['/products']);
}



}
