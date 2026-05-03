import { Component, NgModule, OnInit } from '@angular/core';
import { ResourceService } from '../../services/resource.service';
import { Resource, CreateResourceDto } from '../../models/resource.models';
import { FormControlDirective, FormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';

@Component({
  selector: 'app-resource-management',
  standalone : true,
  templateUrl: './resource-management.component.html',
  imports : [NgIf,FormsModule,NgFor]
})
export class ResourceManagementComponent implements OnInit {
  resources: Resource[] = [];
  isSubmitting = false;
  error = '';
  success = '';

  form: CreateResourceDto = {
    name: '',
    resourceTypeId: 1, 
    maxConcurrentUsage: 1
  };

  constructor(private resourceService: ResourceService) {}

  ngOnInit(): void {
    this.loadResources();
  }

  loadResources(): void {
    this.resourceService.getAll().subscribe({
      next: (res) => {
        this.resources = res;
      },
      error: (err) => {
        console.error(err);
        this.error = 'Failed to load resources.';
      }
    });
  }

  onSubmit(): void {
    this.error = '';
    this.success = '';
    this.isSubmitting = true;

    this.resourceService.create(this.form).subscribe({
      next: (created) => {
        this.success = 'Resource created successfully.';
        this.resources.push(created); 
        this.form = {
          name: '',
          resourceTypeId: this.form.resourceTypeId,
          maxConcurrentUsage: 1
        };
        this.isSubmitting = false;
      },
      error: (err) => {
        console.error(err);
        this.error = 'Failed to create resource.';
        this.isSubmitting = false;
      }
    });
  }
}
