
import { Component, OnInit } from '@angular/core';
import { Product } from '../../models/producto.model';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.html',
  styleUrls: ['./product-list.css']
})
export class ProductListComponent implements OnInit {
  public products: Product[] = [];

  constructor(private productService: ProductService) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  public loadProducts(): void {
    this.productService.getProducts().subscribe(var data => {
      this.products = data;
    };
  }
}
