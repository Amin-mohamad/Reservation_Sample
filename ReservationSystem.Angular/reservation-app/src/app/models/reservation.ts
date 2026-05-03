export interface CreateReservationDto {
    resourceId: number;
    startTime: string;
    endTime: string;
  }
  
  export interface ReservationDto {
    id: number;
    resourceName: string;
    resourceType: string;
    startTime: string;
    endTime: string;
    status: number;
  }
  