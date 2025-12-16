"use client";

import { useState, useRef, useEffect } from "react";
import { useSearchParams } from "react-router-dom";
import type {
  UpdateUserFormData,
  UserFormData,
} from "../schemas/userFormSchema";
import axiosInstance from "@/lib/axios";
import { API_ENDPOINTS } from "@/lib/api";
import { useStore } from "@/store/appStore";
import { useToast } from "@/context/ToastContext";
import type { UserDetail, UserWithRolesAndApps } from "@/types/User";
import MailIcon from "@/components/icons/MailIcon";
import DeleteIcon from "@/components/icons/DeleteIcon";
import EditIcon from "@/components/icons/EditIcon";
import UserForm, { type UserFormRef } from "@/components/forms/UserForm";
import type { Action, Column } from "@/components/common/Table";
import Table from "@/components/common/Table";
import { ErrorBoundary } from "@/components/common/ErrorBoundary";
import AppDialog from "@/components/common/Dialog";
import DeleteConfirmation from "@/components/common/DeleteConfirmation";
import DeleteConfirmationIcon from "@/components/common/DeleteConfirmationIcon";
import { Button } from "@/components/common/Button";
import GroupsTooltip from "@/components/common/GroupsTooltip";
import IMask from "imask";
import { useApiError } from "@/hooks/useApiError";
import CheckIcon from "@/components/icons/CheckIcon";
import CrossIcon from "@/components/icons/CrossIcon";
import { SplitDropdownButton } from "@/components/common/SplitDropdownButton";
import { downloadSpreadsheet } from "@/utility/downloadSpreadsheet";
import { DownloadIcon, UploadIcon } from "lucide-react";

type DialogMode = "add" | "edit" | "delete" | "mail";

interface DialogConfig {
  mode: DialogMode;
  user?: UserFormData | UpdateUserFormData | null;
  userId?: string | null;
}

interface UserFormDataResponse {
  userId: string | null;
  editUser: UpdateUserFormData | null;
}

const phoneMask = IMask.createMask({
  mask: "(000) 000-0000",
});

const columns: Column<UserWithRolesAndApps>[] = [
  { key: "fullName", label: "Name", cellClassName: "whitespace-nowrap" },
  { key: "email", label: "Email", cellClassName: "whitespace-nowrap" },
  {
    key: "phoneNumber",
    label: "Phone Number",
    cellClassName: "whitespace-nowrap",
    render: (user) => {
      if (!user.phoneNumber) return "-";
      phoneMask.resolve(user.phoneNumber);
      return phoneMask.value;
    },
  },
  {
    key: "role",
    label: "Role",
    render: (user) => user.role.name,
  },
  {
    key: "userAppIds",
    label: "Apps",
    render: (row) => <GroupsTooltip items={row.apps} />,
  },
  {
    key: "emailConfirmed",
    label: "Email Verified",
    cellClassName: "min-w-[140px] !text-center",
    render: (row) =>
      row.emailConfirmed ? (
        <CheckIcon className="mx-auto" color="#3c81f3" />
      ) : (
        <CrossIcon className="mx-auto" color="#ADADAD" />
      ),
  },
  { key: "actions", label: "", cellClassName: "max-w-[140px] !text-center" },
];

const Users: React.FC = () => {
  const formRef = useRef<UserFormRef>(null);
  const token = useStore((state) => state.token);
  const { showToast } = useToast();
  const { roles, appGroups, apps } = useStore();
  const [userId, setUserId] = useState<string | null>(null);
  const [users, setUsers] = useState<UserWithRolesAndApps[]>([]);

  const [searchParams, setSearchParams] = useSearchParams();
  const [totalPages, setTotalPages] = useState(1);
  const [currentPage, setCurrentPage] = useState(
    Number(searchParams.get("page")) || 1
  );
  const [rowsPerPage, setRowsPerPage] = useState(
    Number(searchParams.get("rows")) || 10
  );
  const [search, setSearch] = useState(searchParams.get("search") || "");
  const [statusFilter, setStatusFilter] = useState<"Active" | "InActive">(
    (searchParams.get("status") as "Active" | "InActive") || "Active"
  );
  const [emailConfirmed, setEmailConfirmed] = useState<number>(
    searchParams.get("emailConfirmed")
      ? Number(searchParams.get("emailConfirmed"))
      : 2
  );
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [isFetchingData, setIsFetchingData] = useState<boolean>(false);
  const [dialog, setDialog] = useState<DialogConfig | null>(null);
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const [isFetchingFormData, setIsFetchingFormData] = useState<boolean>(false);

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;
    if (
      ![
        "text/csv",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/vnd.ms-excel",
      ].includes(file.type)
    ) {
      showToast("Only CSV or XLSX files are allowed", "error");
      return;
    }

    console.log("Selected file:", file);
    try {
      const formData = new FormData();
      formData.append("file", file);

      const response = await axiosInstance.post(
        API_ENDPOINTS.USERS.IMPORT,
        formData,
        {
          headers: {
            "Content-Type": "multipart/form-data",
          },
        }
      );

      showToast("File uploaded successfully!", "success");
      console.log("Response:", response.data);
    } catch (error) {
      console.error(error);
      showToast("Failed to upload file", "error");
    }
  };

  const openDialog = (
    mode: DialogMode,
    user?: UserFormData | UpdateUserFormData | null,
    userId?: string | null
  ) => {
    setDialog({ mode, user, userId });
  };

  const handleDownload = async (type: string) => {
    downloadSpreadsheet(
      [
        {
          UserName: "john.doe",
          PhoneNumber: "+1-202-555-0147",
          Email: "john.doe@example.com",
          Role: "Admin",
          UserApps: "JLSS; STAR",
          UserAppGroups: "Commodity; Grants Officer Rep; Reviewer;",
          TwoFactorEnabled: true,
        },
        {
          UserName: "jane.smith",
          PhoneNumber: "+1-415-555-0198",
          Email: "jane.smith@example.com",
          Role: "User",
          UserApps: "JLSS",
          UserAppGroups: "Headquarters",
          TwoFactorEnabled: false,
        },
      ],
      "users",
      {
        type: type === "xlsx" ? "xlsx" : "csv",
        headers: [
          "UserName",
          "PhoneNumber",
          "Email",
          "Role",
          "UserApps",
          "UserAppGroups",
          "TwoFactorEnabled",
        ],
        note: `Multiple values seperated by ';' like JLSS; STAR`,
        noteRowIndex: 6,
      }
    );
  };

  const { handleError } = useApiError();

  const closeDialog = () => setDialog(null);

  const renderDialogContent = () => {
    if (!dialog) return null;
    switch (dialog.mode) {
      case "add":
        return (
          <UserForm
            ref={formRef}
            mode="add"
            defaultValues={dialog.user || undefined}
            apps={apps}
            appGroups={appGroups}
            roles={roles}
            onSubmit={handleAddUser}
          />
        );
      case "edit":
        return (
          <UserForm
            ref={formRef}
            mode="edit"
            defaultValues={dialog.user || undefined}
            apps={apps}
            appGroups={appGroups}
            roles={roles}
            onSubmit={handleEditUser}
          />
        );
      case "delete":
        return <DeleteConfirmation />;
      case "mail":
        return (
          <DeleteConfirmation message="Confirm, if you want to send the invitation email?" />
        );
      default:
        return null;
    }
  };

  const renderDialogFooter = () => {
    if (!dialog) return null;

    if (dialog.mode === "delete") {
      return (
        <div className="!flex !items-center !justify-center !gap-4">
          <Button
            type="button"
            onClick={closeDialog}
            className="dark-btn uppercase w-[150px] h-[45px]"
          >
            Cancel
          </Button>
          <Button
            type="button"
            onClick={async () => {
              if (dialog.userId) {
                await deleteUser(dialog.userId);
                closeDialog();
              }
            }}
            className="px-4 py-1.5 w-24 rounded-medium !bg-red-600 !text-white hover:!bg-red-700 !transition-colors before:bg-red-900"
            loading={isSubmitting}
          >
            Delete
          </Button>
        </div>
      );
    }

    if (dialog.mode === "mail") {
      return (
        <div className="!flex !items-center !justify-center !gap-4">
          <Button
            type="button"
            onClick={closeDialog}
            className="dark-btn uppercase w-[150px] h-[45px]"
          >
            Cancel
          </Button>
          <Button
            type="button"
            onClick={async () => {
              try {
                setIsSubmitting(true);
                const response = await axiosInstance.post(
                  `${API_ENDPOINTS.USERS.USER.INVITATION}`,
                  { email: dialog.user?.email }
                );
                if (response.data) {
                  setIsSubmitting(false);
                  closeDialog();
                  showToast("Email sent successfully.", "success");
                }
              } catch (err) {
                setIsSubmitting(false);
                closeDialog();
                handleError(err);
              }
            }}
            className="primary-btn uppercase w-[150px] h-[45px]"
            loading={isSubmitting}
          >
            Send
          </Button>
        </div>
      );
    }

    return (
      <div className="flex justify-center gap-5">
        <Button
          type="button"
          className="dark-btn uppercase w-[150px] h-[45px]"
          onClick={closeDialog}
        >
          Cancel
        </Button>
        <Button
          type="button"
          className="primary-btn uppercase w-[150px] h-[45px]"
          onClick={() => formRef.current?.submit()}
          loading={isSubmitting}
        >
          Save
        </Button>
      </div>
    );
  };

  useEffect(() => {
    const params: Record<string, string> = {};
    if (currentPage > 1) params.page = String(currentPage);
    if (rowsPerPage !== 10) params.rows = String(rowsPerPage);
    if (search) params.search = search;
    if (statusFilter) params.status = statusFilter;
    if (emailConfirmed !== 2) params.emailConfirmed = String(emailConfirmed);

    setSearchParams(params);
  }, [
    currentPage,
    rowsPerPage,
    search,
    statusFilter,
    emailConfirmed,
    setSearchParams,
  ]);

  const actions: Action<UserWithRolesAndApps>[] = [
    {
      type: "edit",
      icon: <EditIcon />,
      label: "Edit User",
      handler: async (row) => {
        try {
          const { userId, editUser } = await getUserFormData(row.id);

          if (userId) setUserId(userId);

          if (editUser && userId) {
            openDialog("edit", editUser, userId);
          }
        } catch (err) {
          handleError(err);
        }
      },
    },
    {
      type: "delete",
      icon: <DeleteIcon />,
      label: "Delete User",
      handler: (row) => {
        setUserId(row.id);
        openDialog("delete", null, row.id);
      },
      visible: (_user, filter) => filter === "Active",
    },
    {
      type: "mail",
      icon: <MailIcon />,
      label: "Send Invitation",
      handler: async (row) => {
        const editUser: UpdateUserFormData = {
          userName: row.userName,
          email: row.email,
          phoneNumber: row.phoneNumber,
          role: row.role.id,
          userApp: row.userAppIds ?? [],
          userAppGroup: row.userAppGroupIds ?? [],
          recordStatus: row.recordStatus !== "InActive",
          twoFectorAuth: row.twoFactorEnabled ?? false,
        };
        openDialog("mail", editUser, row.id);
      },
      visible: (row, filter) => filter === "Active" && !row.emailConfirmed,
    },
  ];

  const getUsers = async () => {
    try {
      const payload = {
        searchString: search,
        status: statusFilter || "Active",
        pagination: {
          pageNumber: currentPage,
          pageSize: rowsPerPage,
        },
        emailConfirm: emailConfirmed,
      };
      setIsFetchingData(true);
      const response = await axiosInstance.post(
        `${API_ENDPOINTS.USERS.LIST}`,
        payload,
        {
          headers: { Authorization: `Bearer ${token?.token}` },
        }
      );
      setUsers(response.data.data || []);
      setTotalPages(response.data.totalPages);
      setIsFetchingData(false);
    } catch (err) {
      handleError(err);
      setIsFetchingData(false);
    }
  };

  const getUserFormData = async (
    id?: string
  ): Promise<UserFormDataResponse> => {
    try {
      setIsFetchingFormData(true);

      let userId: string | null = null;
      let editUser: UpdateUserFormData | null = null;

      if (id) {
        // Only fetch user detail if id exists
        const userRes = await axiosInstance.get<{ data: UserDetail }>(
          API_ENDPOINTS.USERS.GET_USER_DETAIL_BY_ID(id)
        );

        const data = userRes.data.data;
        userId = data.id;

        editUser = {
          userName: data.userName,
          email: data.email,
          phoneNumber: data.phoneNumber,
          role: data.role.id,
          userApp: data.userAppIds ?? [],
          userAppGroup: data.userAppGroupIds ?? [],
          recordStatus: data.recordStatus !== "InActive",
          twoFectorAuth: data.twoFactorEnabled ?? false,
        };
      }

      setIsFetchingFormData(false);
      return { userId, editUser };
    } catch (err) {
      setIsFetchingFormData(false);
      handleError(err);
      throw err;
    }
  };

  useEffect(() => {
    if (!token?.token) return;
    if (search.length === 0 || search.length > 2) {
      getUsers();
    }
  }, [token, currentPage, rowsPerPage, search, statusFilter, emailConfirmed]);

  const handleAddUser = async (data: UserFormData) => {
    try {
      setIsSubmitting(true);
      const result = await axiosInstance.post(
        `${API_ENDPOINTS.USERS.ADD_OR_UPDATE}`,
        {
          userName: data.userName,
          // password: data.password,
          phoneNumber: data.phoneNumber,
          email: data.email,
          roleId: data.role,
          userAppId: data.userApp,
          userAppGroupId: data.userAppGroup,
          recordStatus: data.recordStatus ? "Active" : "InActive",
          twoFactorEnabled: data.twoFectorAuth ?? false,
        }
      );
      await getUsers();
      setIsSubmitting(false);
      closeDialog();
      const resultData = result?.data;
      const resultPayload = resultData?.data;

      if (!resultData) return;

      const type = resultData.isError
        ? "error"
        : resultData.isWarning
        ? "warning"
        : resultPayload?.mailFlag && resultPayload?.resultMessage
        ? "success"
        : "warning";

      const message =
        resultData.isError || resultData.isWarning
          ? resultData.message
          : resultPayload?.resultMessage;

      showToast(message, type);
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const handleEditUser = async (data: UpdateUserFormData) => {
    try {
      setIsSubmitting(true);
      await axiosInstance.post(`${API_ENDPOINTS.USERS.ADD_OR_UPDATE}`, {
        id: userId,
        userName: data.userName,
        phoneNumber: data.phoneNumber,
        email: data.email,
        roleId: data.role,
        userAppId: data.userApp,
        userAppGroupId: data.userAppGroup,
        recordStatus: data.recordStatus ? "Active" : "InActive",
        twoFactorEnabled: data.twoFectorAuth ?? false,
      });
      setIsSubmitting(false);
      await getUsers();
      closeDialog();
      showToast("User updated successfully.", "success");
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const deleteUser = async (id: string) => {
    try {
      setIsSubmitting(true);
      await axiosInstance.delete(`${API_ENDPOINTS.USERS.DELETE(id)}`);
      setIsSubmitting(false);
      await getUsers();
      closeDialog();
      showToast("User deleted successfully.", "success");
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  return (
    <div className="content-wrapper">
      <Table<UserWithRolesAndApps>
        columns={columns}
        data={users}
        actions={actions}
        loading={isFetchingData}
        showSelect
        selectOptions={[
          { label: "All", value: 2 },
          { label: "Unverified", value: 1 },
          { label: "Verified", value: 0 },
        ]}
        selectedValue={emailConfirmed}
        onSelectChange={(val: number | string) => {
          if (typeof val === "number") {
            setEmailConfirmed(val);
          } else if (typeof val === "string") {
            setEmailConfirmed(Number(val));
          }
        }}
        headerButtons={[
          {
            render: () => (
              <SplitDropdownButton
                label="Add User"
                className="w-[178px]"
                loading={dialog?.mode === "add" && isFetchingFormData}
                onClick={async () => {
                  {
                    openDialog("add", undefined, undefined);
                    // await getUserFormData();
                    setUserId(null);
                  }
                }}
                options={[
                  {
                    label: (
                      <>
                        <UploadIcon /> Import
                      </>
                    ),
                    value: "import",
                  },
                  {
                    label: (
                      <>
                        <DownloadIcon className="w-4 h-4" /> CSV
                      </>
                    ),
                    value: "csv",
                  },
                  {
                    label: (
                      <>
                        <DownloadIcon className="w-4 h-4" /> Excel
                      </>
                    ),
                    value: "xlsx",
                  },
                ]}
                onSelect={(val) => {
                  if (val !== "import") {
                    handleDownload(val);
                  } else {
                    fileInputRef.current?.click();
                  }
                }}
                variant="default"
              />
            ),
          },
        ]}
        searchValue={search}
        onSearch={(val) => {
          setSearch(val);
          setCurrentPage(1);
        }}
        onFilterChange={(filter) => {
          setStatusFilter(filter);
          setCurrentPage(1);
        }}
        defaultFilter={statusFilter}
        pagination={{
          currentPage,
          rowsPerPage,
          totalPages,
          onPageChange: setCurrentPage,
          onRowsPerPageChange: (rows) => {
            setRowsPerPage(rows);
            setCurrentPage(1);
          },
        }}
      />

      <ErrorBoundary>
        <AppDialog
          open={!!dialog}
          headerClassName={
            dialog?.mode === "delete" || dialog?.mode === "mail"
              ? "text-center"
              : ""
          }
          footerClassName={
            dialog?.mode === "delete" || dialog?.mode === "mail"
              ? "!px-10 !pb-8 !pt-5"
              : ""
          }
          dialogClassName={
            dialog?.mode === "delete" || dialog?.mode === "mail"
              ? "!max-w-md !w-full"
              : "max-w-[1300px] w-full"
          }
          onOpenChange={(open) => !open && closeDialog()}
          title={
            dialog?.mode === "add"
              ? "Add User"
              : dialog?.mode === "edit"
              ? "Update User"
              : dialog?.mode === "delete"
              ? "Delete User"
              : "Send Invitation"
          }
          icon={
            dialog?.mode === "delete" ? (
              <DeleteConfirmationIcon />
            ) : dialog?.mode === "mail" ? (
              <DeleteConfirmationIcon />
            ) : undefined
          }
          footer={renderDialogFooter()}
        >
          {renderDialogContent()}
        </AppDialog>
      </ErrorBoundary>
      <input
        type="file"
        ref={fileInputRef}
        accept=".csv, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, application/vnd.ms-excel"
        className="hidden"
        onChange={handleFileChange}
      />
    </div>
  );
};

export default Users;
