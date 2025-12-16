export interface AppGroup {
  id: number;
  label: string
  options: Option[]
}

export interface Option {
  value: number
  label: string
}

export interface AppGroupDetail {
  id: number
  userAppId: number
  name: string
  description: string
  recordStatus: string
}
