"use client";

import {
  forwardRef,
  useEffect,
  useImperativeHandle,
  useRef,
  useState,
} from "react";
import {
  Controller,
  useForm,
  type SubmitHandler,
  useWatch,
} from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import type { UserApp } from "@/types/user-app";
import type { AppGroup } from "@/types/app-group";
import type { Role } from "@/types/User";

import { Switch } from "@/components/ui/switch";
import { CustomSelect } from "../common/Select";
import { MultiSelect } from "../common/MultiSelect";
import { IMaskInput } from "react-imask";

import {
  buildUserFormSchema,
  type UpdateUserFormData,
  type UserFormData,
} from "@/schemas/userFormSchema";

export interface UserFormRef {
  submit: () => void;
}

type AddUserFormProps = {
  mode: "add";
  onSubmit: (data: UserFormData) => void | Promise<void>;
  defaultValues?: Partial<UserFormData>;
  apps: UserApp[];
  appGroups: AppGroup[];
  roles: Role[];
};

type EditUserFormProps = {
  mode: "edit";
  onSubmit: (data: UpdateUserFormData) => void | Promise<void>;
  defaultValues?: Partial<UpdateUserFormData>;
  apps: UserApp[];
  appGroups: AppGroup[];
  roles: Role[];
};

export type UserFormProps = AddUserFormProps | EditUserFormProps;

const UserForm = forwardRef<UserFormRef, UserFormProps>(
  ({ defaultValues, mode, onSubmit, apps, appGroups, roles }, ref) => {
    const [selectedAppGroups, setSelectedAppGroups] = useState<AppGroup[]>([]);
    const [resolverReady, setResolverReady] = useState(false);

    const isAdd = mode === "add";

    const safeDefaults: UpdateUserFormData = {
      userName: defaultValues?.userName ?? "",
      email: defaultValues?.email ?? "",
      phoneNumber: defaultValues?.phoneNumber ?? "",
      role: defaultValues?.role ?? "",
      userApp: defaultValues?.userApp ?? [],
      userAppGroup: defaultValues?.userAppGroup ?? [],
      recordStatus: defaultValues?.recordStatus ?? true,
      twoFectorAuth: defaultValues?.twoFectorAuth ?? false,
    };

    const form = useForm<UpdateUserFormData>({
      resolver: async (data, ctx, opts) => {
        if (!resolverReady) return { values: {}, errors: {} };
        const normalizedData: UpdateUserFormData = {
          ...safeDefaults,
          ...data,
          recordStatus: !!data.recordStatus,
          twoFectorAuth: !!data.twoFectorAuth,
        };
        const schema = buildUserFormSchema(apps, appGroups, roles);
        return zodResolver(schema)(normalizedData, ctx, opts);
      },
      defaultValues: safeDefaults,
    });

    const {
      register,
      control,
      formState: { errors },
      reset,
      handleSubmit,
      setValue,
      getValues,
      clearErrors,
    } = form;

    const watchedApps = useWatch({ control, name: "userApp" });
    const watchedGroups = useWatch({ control, name: "userAppGroup" });

    // expose submit to parent
    useImperativeHandle(ref, () => ({
      submit: () => {
        const handler = onSubmit as SubmitHandler<
          typeof isAdd extends true ? UserFormData : UpdateUserFormData
        >;
        return handleSubmit(handler)();
      },
    }));

    // mark resolver ready once props are loaded
    useEffect(() => {
      if (apps.length && appGroups.length && roles.length) {
        setResolverReady(true);
      }
    }, [apps, appGroups, roles]);

    // reset form when defaults/mode changes
    useEffect(() => {
      const resetDefaults: UserFormData | UpdateUserFormData = {
        userName: defaultValues?.userName ?? "",
        email: defaultValues?.email ?? "",
        phoneNumber: defaultValues?.phoneNumber ?? "",
        role: defaultValues?.role ?? "",
        userApp: defaultValues?.userApp ?? [],
        userAppGroup: defaultValues?.userAppGroup ?? [],
        recordStatus: defaultValues?.recordStatus ?? true,
        twoFectorAuth: defaultValues?.twoFectorAuth ?? false,
        ...(isAdd
          ? {
              password:
                (defaultValues as Partial<UserFormData>)?.password ?? "",
              confirmPassword:
                (defaultValues as Partial<UserFormData>)?.confirmPassword ?? "",
            }
          : {}),
      };

      reset(resetDefaults);
    }, [mode, defaultValues, reset, isAdd]);

    // update selected groups when apps change
    useEffect(() => {
      const selectedGroups = appGroups.filter((g) =>
        getValues("userApp").includes(g.id)
      );
      setSelectedAppGroups(selectedGroups);
    }, [appGroups, getValues]);

    useEffect(() => {
      if (!resolverReady) return;

      // 1. Compute allowed group IDs for currently selected apps
      const allowedGroupIds = appGroups
        .filter((g) => watchedApps.includes(g.id))
        .flatMap((g) => (g.options ? g.options.map((opt) => opt.value) : []));

      // 2. If no groups are selected OR all selected groups are valid, clear errors
      const allGroupsValid =
        watchedGroups.length === 0 ||
        watchedGroups.every((g) => allowedGroupIds.includes(g));

      if (allGroupsValid) {
        clearErrors("userAppGroup");
      }

      // 3. Re-run validation whenever apps/groups change
      form.trigger(["userApp", "userAppGroup"]);
    }, [
      watchedApps,
      watchedGroups,
      appGroups,
      clearErrors,
      form,
      resolverReady,
    ]);

    // role-based logic
    const selectedRoleId = useWatch({ control, name: "role" });
    const selectedRole = roles.find((r) => r.id === selectedRoleId);
    const canManageApps = selectedRole?.name?.toLowerCase() === "user";

    // clear apps/groups if role changes from "user" to other
    const prevRoleRef = useRef<string | undefined>(selectedRoleId);
    useEffect(() => {
      const prevRole = prevRoleRef.current;
      if (prevRole !== selectedRoleId) {
        if (!canManageApps) {
          // User changed from 'user' → other role
          setValue("userApp", []);
          setValue("userAppGroup", []);
          setSelectedAppGroups([]);
          clearErrors(["userApp", "userAppGroup"]);
        }
        prevRoleRef.current = selectedRoleId;
      }
    }, [selectedRoleId, selectedRole, setValue, clearErrors]);

    return (
      <form className="grid grid-cols-2 gap-x-10 gap-y-4">
        {/* Full Name */}
        <div className="form-input-group">
          <label className="form-label">Full Name</label>
          <input {...register("userName")} className="form-input" />
          {errors.userName && (
            <p className="error-msg">{errors.userName.message}</p>
          )}
        </div>

        {/* Email */}
        <div className="form-input-group">
          <label className="form-label">Email</label>
          <input {...register("email")} className="form-input" />
          {errors.email && <p className="error-msg">{errors.email.message}</p>}
        </div>

        {/* Phone */}
        <div className="form-input-group">
          <label className="form-label">Phone</label>
          <Controller
            name="phoneNumber"
            control={control}
            render={({ field }) => (
              <IMaskInput
                {...field}
                mask="(000) 000-0000"
                unmask={true}
                placeholder="(123) 456-7890"
                className="form-input"
                onAccept={(value) => field.onChange(value)}
              />
            )}
          />
          {errors.phoneNumber && (
            <p className="error-msg">{errors.phoneNumber.message}</p>
          )}
        </div>

        {/* Role */}
        <div className="form-input-group">
          <Controller
            name="role"
            control={control}
            render={({ field }) => (
              <CustomSelect
                label="Role"
                placeholder="Select Role"
                options={roles.map((r) => ({ value: r.id, label: r.name }))}
                value={field.value}
                onChange={(val) => field.onChange(val)}
              />
            )}
          />
          {errors.role && <p className="error-msg">{errors.role.message}</p>}
        </div>

        {/* Apps + Groups */}
        <div className="grid grid-cols-5 gap-x-5 gap-y-4">
          {/* Apps */}
          <div className="form-input-group col-span-2">
            <Controller
              name="userApp"
              control={control}
              render={({ field }) => (
                <MultiSelect
                  label="Apps"
                  placeholder="Select Apps"
                  options={apps.map((a) => ({ value: a.id, label: a.name }))}
                  values={field.value || []}
                  disabled={!canManageApps}
                  onChange={(vals) => {
                    field.onChange(vals);
                    if (!canManageApps) return;

                    const allowedGroupIds = appGroups
                      .filter((g) => vals.includes(g.id))
                      .flatMap((g) =>
                        g.options ? g.options.map((opt) => opt.value) : []
                      );

                    const updatedUserAppGroup =
                      getValues("userAppGroup")?.filter((val: number) =>
                        allowedGroupIds.includes(val)
                      ) || [];

                    setValue("userAppGroup", updatedUserAppGroup);

                    const selectedGroupsForUI = appGroups.filter((g) =>
                      vals.includes(g.id)
                    );
                    setSelectedAppGroups(selectedGroupsForUI);
                  }}
                />
              )}
            />
            {errors.userApp && (
              <p className="error-msg">{errors.userApp.message}</p>
            )}
          </div>

          {/* Groups */}
          <div className="form-input-group col-span-3">
            <Controller
              name="userAppGroup"
              control={control}
              render={({ field }) => (
                <MultiSelect
                  label="Groups"
                  placeholder="Select Group"
                  optionGroups={selectedAppGroups}
                  values={field.value || []}
                  disabled={!canManageApps || selectedAppGroups.length === 0}
                  onChange={field.onChange}
                />
              )}
            />
            {errors.userAppGroup && (
              <p className="error-msg">{errors.userAppGroup.message}</p>
            )}
          </div>
        </div>

        {/* Switches */}
        <div className="flex items-center gap-x-5 gap-y-4 mt-[30px]">
          {/* Record status */}
          <div>
            <Controller
              name="recordStatus"
              control={control}
              render={({ field }) => (
                <div className="flex items-center space-x-2">
                  <Switch
                    checked={field.value}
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

          {/* 2FA */}
          <div>
            <Controller
              name="twoFectorAuth"
              control={control}
              render={({ field }) => (
                <div className="flex items-center space-x-2">
                  <Switch
                    checked={field.value}
                    onCheckedChange={field.onChange}
                    id="two-factor"
                  />
                  <label
                    htmlFor="two-factor"
                    className="text-sm font-medium text-white leading-none peer-disabled:cursor-not-allowed peer-disabled:opacity-70"
                  >
                    {field.value
                      ? "Disable 2-Step Verification"
                      : "Enable 2-Step Verification"}
                  </label>
                </div>
              )}
            />
          </div>
        </div>
      </form>
    );
  }
);

UserForm.displayName = "UserForm";
export default UserForm;
