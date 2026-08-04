import React, { forwardRef, useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronDownIcon from "mdi-react/ChevronDownIcon";
import {
  DropdownToggle,
  DropdownItem,
  DropdownMenu,
  UncontrolledDropdown,
} from "reactstrap";
import { systemActions } from "../../../redux/actions";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../system/global-enums";
import Protect from "../RBAC-HOC/Wrapper";
import AlertDeleteModal from "../AlertModal/AlertModal";
import AlertTransactionActionsModal from "../AlertModal/AlertModal";
import ChangeViewModal from "../ChangeViewModal/ChangeViewModal";

const Toolbar = forwardRef((props, ref) => {
  const { t } = useTranslation("common");

  const [changeViewModal, setChangeViewModal] = useState(false);
  const changeViewToggle = () => {
    setChangeViewModal((prevState) => !prevState);
  };

  const [deleteModal, setDeleteModal] = useState(false);
  const deleteToggle = () => {
    setDeleteModal((prevState) => !prevState);
  };

  const getSelectedIds = () => {
    let ids = [];

    const SelectedRows = [...props.selectedRows];
    if (SelectedRows.length > 0) {
      SelectedRows.forEach((row) => {
        ids = [...ids, row.id];
      });
    }
    return ids;
  };

  const deleteHandler = () => {
    deleteToggle();
    let ids = getSelectedIds();

    props.getData(ids, GLOBAL_TABLE_ACTIONS.DELETE);
    props.resetSelectedRows([]);
  };

  const [currentTransactionAction, setCurrentTransactionAction] = useState("");
  const [transactionActionModal, setTransactionActionModal] = useState(false);
  const transactionActionToggle = () => {
    setTransactionActionModal((prevState) => !prevState);
  };

  const transactionActionHandler = () => {
    transactionActionToggle();
    let ids = getSelectedIds();

    props.getData(
      ids,
      currentTransactionAction,
      GLOBAL_TABLE_ACTIONS.SCREEN_ACTIONS
    );
    props.resetSelectedRows([]);
  };

  return (
    <React.Fragment>
      <UncontrolledDropdown>
        <DropdownToggle
          className="icon icon--right  dropdown_button_border_right dropdown_button_border_left"
          color="success"
          disabled={props.isFormActivity}
        >
          <i className="fas fa-pencil-alt" />{" "}
          <span className="names-on-smaller-screens">{t("actions")}</span>
          <ChevronDownIcon />
        </DropdownToggle>
        <DropdownMenu className="dropdown__menu" color="success">
          {props.screenConfiguration.actionEdit ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="dropdown_edit"
            >
              <DropdownItem
                onClick={(event) => {
                  if (props.selectedRows.length === 1) {
                    event.stopPropagation();

                    props.getData(
                      props.selectedRows[0],
                      GLOBAL_TABLE_ACTIONS.EDIT
                    );
                  } else if (props.selectedRows.length > 1) {
                    event.stopPropagation();

                    props.getData(
                      props.selectedRows,
                      GLOBAL_TABLE_ACTIONS.MULTI_EDIT
                    );
                  } else {
                    props.resetModel();
                  }
                }}
                disabled={props.showActionDropdown}
                className="disabled_cursor"
              >
                {t("bulk_edit")}
              </DropdownItem>
            </Protect>
          ) : (
            ""
          )}

          {props.screenConfiguration.actionAdd ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="dropdown_Add"
            >
              <DropdownItem
                onClick={() => {
                  props.getData("", GLOBAL_TABLE_ACTIONS.BULK_ADD);
                }}
              >
                {t("bulk_add")}
              </DropdownItem>
            </Protect>
          ) : (
            ""
          )}

          {props.screenConfiguration.delete ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_delete"
            >
              <DropdownItem
                onClick={() => {
                  deleteToggle();
                }}
                disabled={props.showActionDropdown}
                className="disabled_cursor"
              >
                {t("delete")}
              </DropdownItem>
            </Protect>
          ) : (
            ""
          )}

          {props.screenConfiguration.repostAction &&
          props.screenConfiguration.repostAction === true ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="action_repost"
            >
              <DropdownItem
                onClick={() => {
                  setCurrentTransactionAction(t("reposted"));
                  transactionActionToggle();
                }}
                disabled={
                  props.showActionDropdown || props.isFilterActionsDisable
                }
                className="disabled_cursor"
              >
                {t("repost")}
              </DropdownItem>
            </Protect>
          ) : (
            ""
          )}

          {props.screenConfiguration.manuallyCloseAction &&
          props.screenConfiguration.manuallyCloseAction === true ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="action_manually_closed"
            >
              <DropdownItem
                onClick={() => {
                  setCurrentTransactionAction(t("manually_closed"));
                  transactionActionToggle();
                }}
                disabled={
                  props.showActionDropdown || props.isFilterActionsDisable
                }
                className="disabled_cursor"
              >
                {t("manually_closed")}
              </DropdownItem>
            </Protect>
          ) : (
            ""
          )}

          <DropdownItem
            onClick={() => {
              changeViewToggle();
            }}
          >
            {t("change_view")}
          </DropdownItem>
        </DropdownMenu>
      </UncontrolledDropdown>

      <ChangeViewModal
        changeViewModal={changeViewModal}
        changeViewToggle={changeViewToggle}
        setColumnPreferences={props.setColumnPreferences}
      />

      <AlertDeleteModal
        modal={deleteModal}
        toggle={deleteToggle}
        function={deleteHandler}
        message={
          props.selectedRows.length === 1
            ? t("delete_msg")
            : `${t("multi_delete_pt1")}
              ${
                !props.everythingSelected
                  ? props.selectedRows.length
                  : props.total
              }  
              ${t("multi_delete_pt2")}`
        }
      />

      <AlertTransactionActionsModal
        modal={transactionActionModal}
        toggle={transactionActionToggle}
        function={transactionActionHandler}
        message={`${props.selectedRows.length} Transaction(s) will be ${currentTransactionAction}.`}
      />
    </React.Fragment>
  );
});

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  showActionDropdown: state.system.actionDropdown,
  selectedRows: state.system.selectedRows,
  everythingSelected: state.system.everythingSelected,
  isFilterActionsDisable: state.suspectTransaction.isFilterActionsDisable,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  resetSelectedRows: (data) => dispatch(systemActions.selectedRows(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps, null, {
  forwardRef: true,
})(Toolbar);
