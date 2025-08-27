export class Inquiry {
  constructor(
    public id: number,
    public name: string,
    public phone: string,
    public email: string,
    public departmentId: number,
    public description: string,
    public date: Date
  ) { }
}
