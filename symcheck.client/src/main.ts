import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';

import { AppModule } from './app/app.module';
import { addIcons } from 'ionicons';
import * as allIcons from 'ionicons/icons';


platformBrowserDynamic().bootstrapModule(AppModule)
  .catch(err => console.error(err));

  addIcons(allIcons);