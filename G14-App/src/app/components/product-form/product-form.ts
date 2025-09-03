import { Component, EventEmitter, Output } from '@angular/core';
import { Product } from '../../models/product.model';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-product-form',
  templateUrl: './product-form.component.html',
  styleUrls: ['./product-form.component.css']
})
export class ProductFormComponent {
  public product: Product = { nome: '', preco: 0, estoque: 0 };

  @Output() productAdd = new EventEmitter<void>();

  constructor(private productService: ProductService) { }

  public onSubmit(): void {
    this.productService.addProduct(this.product).subscribe({
      next: () => {
        alert('Produto cadastrado com sucesso!');
        this.productAdd.emit();
        this.product = { name: '', description:'' price: 0, stock: 0 };
      },
      error: (err) => {
        alert('Erro ao cadastrar produto.');
        console.error(err);
      }
    });
  }
}
