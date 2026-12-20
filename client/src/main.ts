import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));


  // this is main entry fike to our angular application when we start our angular service , then 
  // it bootstraps the application and loads the root(i, e App see above inside parameter) component and it aslo
  // suupliess globalconfiguration (via  appconfig)