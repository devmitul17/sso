"use client";

import { useEffect, useRef, useState } from "react";
import { useSearchParams } from "react-router-dom";
import type { AppGroupData, AppGroupInput } from "../schemas/appGroupSchema";
import AppGroupForm, {
  type AppGroupFormRef,
} from "@/components/forms/AppGroupForm";
import type { Action, Column } from "@/components/common/Table";
import Table from "@/components/common/Table";
import type { AppGroup, AppGroupDetail } from "@/types/app-group";
import EditIcon from "@/components/icons/EditIcon";
import DeleteIcon from "@/components/icons/DeleteIcon";
import { useStore } from "@/store/appStore";
import { API_ENDPOINTS } from "@/lib/api";
import axiosInstance from "@/lib/axios";
import { useToast } from "@/context/ToastContext";
import AppDialog from "@/components/common/Dialog";
import DeleteConfirmation from "@/components/common/DeleteConfirmation";
import DeleteConfirmationIcon from "@/components/common/DeleteConfirmationIcon";
import { Button } from "@/components/common/Button";
import { useApiError } from "@/hooks/useApiError";

type DialogMode = "add" | "edit" | "delete";

interface DialogConfig {
  mode: DialogMode;
  appGroup?: Partial<AppGroupData> | null;
  appGroupId?: number | null;
}

type TransformedItem = {
  appId: number;
  appName: string;
  appGroupId: number;
  appGroupName: string;
};

interface AppGroupRequestBody {
  name: string;
  description: string;
  userAppId: number;
  recordStatus: string;
  id?: number | null;
}

const columns: Column<TransformedItem>[] = [
  { key: "appName", label: "App" },
  { key: "appGroupName", label: "Group" },
  { key: "actions", label: "", cellClassName: "max-w-[100px] !text-center" },
];

const UserGroups: React.FC = () => {
  const formRef = useRef<AppGroupFormRef>(null);
  const { showToast } = useToast();
  const token = useStore((state) => state.token);
  const { handleError } = useApiError();
  const { setAppGroups } = useStore();
  const [searchParams, setSearchParams] = useSearchParams();
  const [totalPages, setTotalPages] = useState(1);

  const [currentPage, setCurrentPage] = useState(
    Number(searchParams.get("page")) || 1
  );
  const [rowsPerPage, setRowsPerPage] = useState(
    Number(searchParams.get("rows")) || 20
  );
  const [search, setSearch] = useState(searchParams.get("search") || "");
  const [statusFilter, setStatusFilter] = useState<"Active" | "InActive">(
    (searchParams.get("status") as "Active" | "InActive") || "Active"
  );

  const [transformedData, setTransformedData] = useState<TransformedItem[]>([]);
  const [userRoles, setUserRoles] = useState<{ id: string; name: string }[]>(
    []
  );

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isFetchingData, setIsFetchingData] = useState(false);

  const [dialog, setDialog] = useState<DialogConfig | null>(null);

  const openDialog = (
    mode: DialogMode,
    appGroup?: Partial<AppGroupData> | null,
    appGroupId?: number | null
  ) => {
    setDialog({ mode, appGroup, appGroupId });
  };

  const closeDialog = () => setDialog(null);

  const actions: Action<TransformedItem>[] = [
    {
      type: "edit",
      icon: <EditIcon />,
      label: "Edit Group",
      handler: async (row) => {
        try {
          const response = await axiosInstance.get(
            API_ENDPOINTS.USER_APP_GROUP.GET_USER_APP_GROUP_BY_ID(
              row.appGroupId
            )
          );
          const userAppGroup: AppGroupDetail = response.data.data;

          const editAppGroup: Partial<AppGroupData> = {
            name: userAppGroup.name,
            description: userAppGroup.description,
            appId: userAppGroup.userAppId,
            recordStatus: userAppGroup.recordStatus === "Active",
          };

          openDialog("edit", editAppGroup, row.appGroupId);
        } catch (err) {
          handleError(err);
        }
      },
    },
    {
      type: "delete",
      icon: <DeleteIcon />,
      label: "Delete Group",
      handler: (row) => {
        openDialog("delete", null, row.appGroupId);
      },
      visible: (_group, filter) => filter === "Active",
    },
  ];

  const handleSave = async (data: AppGroupInput) => {
    const isEditMode = dialog?.mode === "edit";
    const requestBody: AppGroupRequestBody = {
      name: data.name,
      description: data.description,
      userAppId: data.appId,
      recordStatus: data.recordStatus ? "Active" : "InActive",
      ...(isEditMode && { id: dialog?.appGroupId }),
    };

    try {
      setIsSubmitting(true);
      await axiosInstance.post(
        API_ENDPOINTS.USER_APP_GROUP.ADD_OR_UPDATE,
        requestBody
      );
      setIsSubmitting(false);
      await getUserGroups();
      closeDialog();
      showToast(
        `App group ${isEditMode ? "updated" : "added"} successfully.`,
        "success"
      );
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const deleteAppGroup = async (id: number) => {
    try {
      setIsSubmitting(true);
      await axiosInstance.delete(API_ENDPOINTS.USER_APP_GROUP.DELETE(id));
      setIsSubmitting(false);
      await getUserGroups();
      closeDialog();
      showToast("Group deleted successfully.", "success");
    } catch (err) {
      setIsSubmitting(false);
      handleError(err);
    }
  };

  const renderDialogContent = () => {
    if (!dialog) return null;

    switch (dialog.mode) {
      case "add":
      case "edit":
        return (
          <AppGroupForm
            userRoles={userRoles}
            ref={formRef}
            defaultValues={dialog.appGroup ?? undefined}
            mode={dialog.mode}
            onSubmit={handleSave}
          />
        );
      case "delete":
        return (
          <DeleteConfirmation message="Are you sure you want to delete this group?" />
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
              if (dialog.appGroupId) {
                await deleteAppGroup(dialog.appGroupId);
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

    setSearchParams(params, { replace: true });
  }, [currentPage, rowsPerPage, search, statusFilter, setSearchParams]);

  useEffect(() => {
    if (!token?.token) return;

    if (search.length === 0 || search.length > 2) {
      getApps();
      getUserGroups();
    }
  }, [token, currentPage, rowsPerPage, search, statusFilter]);

  const getApps = async () => {
    try {
      const payload = {
        searchString: search,
        pagination: { pageNumber: 1, pageSize: 30 },
      };
      setIsFetchingData(true);
      const response = await axiosInstance.post(
        API_ENDPOINTS.USER_APP.LIST,
        payload
      );
      setUserRoles(response.data.data);
      setIsFetchingData(false);
    } catch (err) {
      setIsFetchingData(false);
      handleError(err);
    }
  };

  const getUserGroups = async () => {
    try {
      const payload = {
        searchString: search,
        status: statusFilter || "Active",
        pagination: { pageNumber: currentPage, pageSize: rowsPerPage },
      };

      const response = await axiosInstance.post(
        API_ENDPOINTS.USER_APP_GROUP.GROUP_BY_APP,
        payload
      );
      setAppGroups(response.data.data);
      setTotalPages(response.data.totalPages);

      const transformed: TransformedItem[] = [];
      response.data.data.forEach((app: AppGroup) => {
        app.options.forEach((option) => {
          transformed.push({
            appId: app.id,
            appName: app.label,
            appGroupId: option.value,
            appGroupName: option.label,
          });
        });
      });
      setTransformedData(transformed);
    } catch (err) {
      handleError(err);
    }
  };

  return (
    <div className="content-wrapper">
      <Table<TransformedItem>
        columns={columns}
        data={transformedData}
        actions={actions}
        loading={isFetchingData}
        addButtonLabel="Add Group"
        onAdd={() => openDialog("add")}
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
          rowsOptions: [20,50],
          onPageChange: setCurrentPage,
          onRowsPerPageChange: (rows) => {
            setRowsPerPage(rows);
            setCurrentPage(1);
          },
        }}
      />

      {/* Unified Dialog */}
      <AppDialog
        open={!!dialog}
        onOpenChange={(open) => {
          if (!open) closeDialog();
        }}
        title={
          dialog?.mode === "add"
            ? "Add Group"
            : dialog?.mode === "edit"
            ? "Edit Group"
            : dialog?.mode === "delete"
            ? "Delete Group"
            : ""
        }
        icon={
          dialog?.mode === "delete" ? <DeleteConfirmationIcon /> : undefined
        }
        bodyClass={
          dialog?.mode === "add" || dialog?.mode === "edit"
            ? "!px-10"
            : "!px-10 !mt-7"
        }
        headerClassName={
          dialog?.mode === "delete"
            ? "px-10 pt-8 text-center"
            : "!px-10 !pt-10 !pb-0"
        }
        footerClassName={
          dialog?.mode === "delete"
            ? "!px-10 !pb-8 !pt-5"
            : "!px-10 !pt-8 !pb-10"
        }
        dialogClassName={
          dialog?.mode === "delete"
            ? "!max-w-md !w-full"
            : "max-w-[650px] w-full"
        }
        footer={renderDialogFooter()}
      >
        {renderDialogContent()}
      </AppDialog>
    </div>
  );
};

export default UserGroups;
