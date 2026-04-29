export interface Server {
    id: number;
    name: string;
    image: string;
    createdAt: string;
    updatedAt: string;
    ownerId?: number;
}