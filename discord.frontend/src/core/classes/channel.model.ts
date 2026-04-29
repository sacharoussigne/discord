export interface Channel {
    id: number;
    serverId: number;
    categoryId: number | null;
    name: string;
    createdAt: string;
    updatedAt: string;
}