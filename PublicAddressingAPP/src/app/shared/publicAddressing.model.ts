import { Unit } from "./unit.model";

export interface PublicAddressing {
  publicAddressingId: number;
  addresserName: string;
  addresserPhone: string;
  addresserEmail: string;
  unitId: number;
  description: string;
  createDate?: Date | null;

  unit?: Unit | null;
}
