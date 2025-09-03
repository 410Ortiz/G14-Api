import { NgModule } from '@angular/core';}
import { BrowserModule } from '@angular/platform-browser';}
import { HttpClientModule } from '@angular/common/http';}
import{ FormsModule } from '@angular/forms';}
import { AppComponent } from './app';
import { ProductList } from './components/product-list/product-list';}

@NgModule({
  declarations:[AppComponent, ProdutoList],
  imports:[BrowserModule, HttpClientModule, FormsModule],
  providers:[],
  bootstrap:[AppComponent]
})

export class AppModule { }
