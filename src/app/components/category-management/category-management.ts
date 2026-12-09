
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  CategoryService,
  Category,
  CategoryCreate
} from '../../services/category.service';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {

  categories: Category[] = [];

  categoryName: string = '';
  description: string = '';

  editingId: number | null = null;
  errorMessage: string = '';
  successMessage: string = '';
  isLoading: boolean = false;

  constructor(
    private categoryService: CategoryService
  ) {}

  // Load categories when component starts
  ngOnInit(): void {
    this.loadCategories();
  }

  // Get all categories
  loadCategories(): void {
    this.isLoading = true;

    this.categoryService.getCategories().subscribe({
      next: (data: Category[]) => {
        this.categories = data;
        this.errorMessage = '';
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.errorMessage =
          'Unable to load categories. Check your backend API.';
        this.isLoading = false;
      }
    });
  }

  // Add or update category
  saveCategory(): void {

    this.errorMessage = '';
    this.successMessage = '';

    if (!this.categoryName.trim()) {
      this.errorMessage = 'Category name is required.';
      return;
    }

    const category: CategoryCreate = {
      categoryName: this.categoryName.trim(),
      description: this.description.trim()
    };

    // Add new category
    if (this.editingId === null) {

      this.categoryService.addCategory(category).subscribe({
        next: () => {
          this.successMessage = 'Category added successfully!';
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          console.error('Error adding category:', error);
          this.errorMessage =
            error.error?.message || 'Unable to add category.';
        }
      });

    } else {

      // Update existing category
      const updatedCategory: Category = {
        categoryId: this.editingId,
        categoryName: category.categoryName,
        description: category.description,
        isActive: true
      };

      this.categoryService.updateCategory(
        this.editingId,
        updatedCategory
      ).subscribe({
        next: () => {
          this.successMessage = 'Category updated successfully!';
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          console.error('Error updating category:', error);
          this.errorMessage =
            error.error?.message || 'Unable to update category.';
        }
      });
    }
  }

  // Select category for editing
  editCategory(category: Category): void {
    this.editingId = category.categoryId;
    this.categoryName = category.categoryName;
    this.description = category.description || '';

    this.errorMessage = '';
    this.successMessage = '';
  }

  // Delete category
  deleteCategory(id: number): void {

    const confirmed = confirm(
      'Are you sure you want to delete this category?'
    );

    if (!confirmed) {
      return;
    }

    this.categoryService.deleteCategory(id).subscribe({
      next: () => {
        this.successMessage = 'Category deleted successfully!';
        this.loadCategories();
      },
      error: (error) => {
        console.error('Error deleting category:', error);
        this.errorMessage =
          'Unable to delete category. It may contain products.';
      }
    });
  }

  // Clear form
  resetForm(): void {
    this.categoryName = '';
    this.description = '';
    this.editingId = null;
  }
}
