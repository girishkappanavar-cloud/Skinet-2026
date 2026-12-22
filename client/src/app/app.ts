import { Component } from '@angular/core';
import { Header } from './layout/header/header';

import { RouterOutlet } from '@angular/router';

@Component({
  imports: [Header, RouterOutlet],
  selector: 'app-root', // this is called app root bcz this is going to sit at top
  styleUrl: './app.css', // style of root component
  templateUrl: './app.html', // this is a view of component
})
// export class App implements OnInit {
//   private baseUrl = 'https://localhost:5001/api';

//   protected readonly title = signal('Skinet'); // this is a signal that is used to store the title of the application.
//   // It is a reactive variable, when the value of the signal changes, then angular will detect this change and re-render any component that using this particaular signal.
//   private http = inject(HttpClient); // using this system no primary constructor is needed wher we take object of HttpClient

//   protected products = signal<any>([]); // assigned products with empty list

//   ngOnInit(): void {
//     //  this Observable approach to fetch data used till angular 20 , now angluar is moving towards Signal
//     this.http.get<any>(this.baseUrl + '/products').subscribe({
//       next: (Response) => this.products.set(Response.data),
//       error: (error) => console.log(error),
//       complete: () => console.log('complete'),
//     });
//   }
// }

// this is a root app component of angular application.
// It is the entry point of the application. It is defined in the index.html file as <app-root></app-root>.
// the one that sits at the top of the component tree and contains all other components. It is the main component that is bootstrapped when the application starts.
export class App {
  // private baseUrl = 'https://localhost:5001/api'; moved to service file
  // protected readonly title = signal('Skinet');
  //protected productsResource = httpResource<Pagination<Product>>(() => `${this.baseUrl}/products`); moved to service file

  // protected shopService = inject(ShopService);moved to service file
}
