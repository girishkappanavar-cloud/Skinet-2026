import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [],
  selector: 'app-root',  // this is called app root bcz this is going to sit at top
  styleUrl: './app.css',  // style of root component 
  templateUrl: './app.html',  // this is a view of component 
})
export class App {
  protected readonly title = signal('Skinet');  // this is a signal that is used to store the title of the application. 
  // It is a reactive variable, when the value of the signal changes, then angular will detect this change and re-render any component that using this particaular signal.
}





// this is a root app component of angular application. 
// It is the entry point of the application. It is defined in the index.html file as <app-root></app-root>.
// the one that sits at the top of the component tree and contains all other components. It is the main component that is bootstrapped when the application starts.