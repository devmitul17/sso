"use client";

import { forwardRef, useImperativeHandle } from "react";
import { Controller, useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  appGroupSchema,
  type AppGroupData,
  type AppGroupInput,
} from "@/schemas/appGroupSchema";
import { CustomSelect } from "../common/Select";
import { Switch } from "../ui/switch";

interface AppGroupFormProps {
  userRoles: { id: string; name: string }[];
  defaultValues?: Partial<AppGroupData>;
  mode?: "add" | "edit";
  onSubmit: (data: AppGroupInput) => void | Promise<void>;
  apps?: { id: number; name: string }[];
}

export interface AppGroupFormRef {
  submit: () => void;
}

const AppGroupForm = forwardRef<AppGroupFormRef, AppGroupFormProps>(
  ({ defaultValues, userRoles=[] ,onSubmit }, ref) => {

    const {
      register,
      handleSubmit,
      control,
      formState: { errors },
    } = useForm<AppGroupInput>({
      resolver: zodResolver(appGroupSchema),
      defaultValues,
    });

    // expose submit method to parent
    useImperativeHandle(ref, () => ({
      submit: () => handleSubmit(onSubmit)(),
    }));


    return (
      <form className="flex flex-col gap-y-4">
        {/* AppId */}
        <div className="form-input-group">
          <Controller
            name="appId"
            control={control}
            render={({ field }) => (
              <CustomSelect
                label="App"
                placeholder="Select App"
                options={userRoles.map((a) => ({ value: a.id, label: a.name }))}
                value={field.value}
                onChange={field.onChange}
              />
            )}
          />
          {errors.appId && <p className="error-msg">{errors.appId.message}</p>}
        </div>

        {/* Name */}
        <div className="form-input-group">
          <label className="form-label">Name</label>
          <input {...register("name")} className="form-input" />
          {errors.name && <p className="error-msg">{errors.name.message}</p>}
        </div>

        {/* Description */}
        <div className="form-input-group">
          <label className="form-label">Description</label>
          <textarea
            {...register("description")}
            className="form-input resize-none"
            rows={4}
          />
          {errors.description && (
            <p className="error-msg">{errors.description.message}</p>
          )}
        </div>

        {/* Record status */}
        <div>
          <Controller
            name="recordStatus"
            control={control}
            render={({ field }) => (
              <div className="flex items-center space-x-2">
                <Switch
                  checked={field.value as boolean}
                  onCheckedChange={field.onChange}
                  id="recordStatus"
                />
                <label
                  htmlFor="recordStatus"
                  className="text-sm font-medium text-white leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70"
                >
                  {field.value ? "Active" : "Inactive"}
                </label>
              </div>
            )}
          />
        </div>
      </form>
    );
  }
);

AppGroupForm.displayName = "AppGroupForm";
export default AppGroupForm;
