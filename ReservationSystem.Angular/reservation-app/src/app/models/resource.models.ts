export interface Resource {
    id: number;
    name: string;
    resourceTypeName: string;
    maxConcurrentUsage: number;
  }
  
  export interface CreateResourceDto {
    name: string;
    resourceTypeId: number;
    maxConcurrentUsage: number;
  }
  
  export interface ResourceType {
    id: number;
    name: string;
  }
  