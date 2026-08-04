import React, { forwardRef, useImperativeHandle, useState } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronDownIcon from "mdi-react/ChevronDownIcon";
import {
  Button,
  DropdownToggle,
  DropdownItem,
  DropdownMenu,
  Input,
  FormGroup,
  Label,
  UncontrolledDropdown,
} from "reactstrap";
import Protect from "../RBAC-HOC/Wrapper";
import DragableModal from "../DragableModal/DragableModal";
import {
  EXPORT_TYPES,
  GENERIC_CRUD,
  EXPORT_OPTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../system";
import { globalSystemConstants } from "../../../constants";

const { RETRIEVE_All } = GENERIC_CRUD;

const Toolbar = forwardRef((props, ref) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex(
        (f) => f === globalSystemConstants.EXPORT_MODAL + type
      ),
    [props.spinnerActions]
  );

  const [exportModal, setExportModal] = useState(false);
  const [exportOption, setExportOption] = useState(EXPORT_OPTIONS.ALL_DATA);
  const [exportType, setExportType] = useState(EXPORT_TYPES.EXCEL);

  const toggle = () => {
    setExportModal(!exportModal);
  };

  const openExportPopup = (type) => {
    setExportType(type);
    setExportModal(true);
  };

  const onExportTypeChanged = (e) => {
    setExportOption(+e.target.value);
  };

  useImperativeHandle(ref, () => ({
    getAlert() {
      alert("getAlert from Child");
    },
    closeExportModal() {
      setExportModal(false);
    },
  }));

  return (
    <React.Fragment>
      <UncontrolledDropdown>
        <DropdownToggle
          className="icon icon--right  dropdown_button_border_right"
          color="success"
          disabled={props.isFormActivity}
        >
          <i className="fa  fa-file" />{" "}
          <span className="names-on-smaller-screens">{t("export")}</span>
          <ChevronDownIcon />
        </DropdownToggle>
        <DropdownMenu className="dropdown__menu" color="success">
          {props.screenConfiguration.exportExcel ? (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="grid_export_excel"
            >
              <DropdownItem
                onClick={() => openExportPopup(EXPORT_TYPES.EXCEL)}
                className="disabled_cursor"
              >
                Excel
              </DropdownItem>
            </Protect>
          ) : (
            ""
          )}
          {props.screenConfiguration.exportPdf ? (
            <>
              <DropdownItem divider />
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="grid_export_pdf"
              >
                <DropdownItem
                  onClick={() => openExportPopup(EXPORT_TYPES.PDF)}
                  className="disabled_cursor"
                >
                  PDF
                </DropdownItem>
              </Protect>
            </>
          ) : (
            ""
          )}
          {props.screenConfiguration.exportCsv ? (
            <>
              <DropdownItem divider />
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="grid_export_csv"
              >
                <DropdownItem
                  onClick={() => openExportPopup(EXPORT_TYPES.CSV)}
                  className="disabled_cursor"
                >
                  CSV
                </DropdownItem>
              </Protect>
            </>
          ) : (
            ""
          )}
        </DropdownMenu>
      </UncontrolledDropdown>

      <DragableModal
        size="sm"
        modal={exportModal}
        toggle={toggle}
        headerTitle={t("export_type")}
      >
        <div>
          <FormGroup tag="fieldset">
            <FormGroup check className="pr-4">
              <Label check className="radio-label">
                <Input
                  type="radio"
                  name="radio1"
                  className="radio__Btn__rtl"
                  value={EXPORT_OPTIONS.ALL_DATA}
                  checked={exportOption === EXPORT_OPTIONS.ALL_DATA}
                  onChange={onExportTypeChanged}
                />{" "}
                {t("all_data")}
              </Label>
            </FormGroup>
            <FormGroup check className="radio-field pr-4">
              <Label check className="radio-label">
                <Input
                  type="radio"
                  name="radio1"
                  className="radio__Btn__rtl"
                  value={EXPORT_OPTIONS.GRID_DATA}
                  checked={exportOption === EXPORT_OPTIONS.GRID_DATA}
                  onChange={onExportTypeChanged}
                />{" "}
                {t("grid_data")}
              </Label>
            </FormGroup>
            <FormGroup check className="radio-field pr-4">
              <Label className="radio-label" check>
                <Input
                  type="radio"
                  name="radio1"
                  className="radio__Btn__rtl"
                  value={EXPORT_OPTIONS.SELECTED_ROWS}
                  checked={exportOption === EXPORT_OPTIONS.SELECTED_ROWS}
                  disabled={props.selectedRows.length < 1}
                  onChange={onExportTypeChanged}
                />{" "}
                {t("selected_rows")}
              </Label>
            </FormGroup>
          </FormGroup>
          <hr />
        </div>

        {spinner(RETRIEVE_All) > -1 ? (
          <div className="text-center">
            <div className="spinner">
              <LoadingIcon />
            </div>
          </div>
        ) : (
          <Button
            type="button"
            color="success"
            className="submit-button"
            onClick={() => {
              props.exportData(exportType, exportOption, props.selectedRows);
            }}
          >
            {t("export")}
          </Button>
        )}
      </DragableModal>
    </React.Fragment>
  );
});

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  selectedRows: state.system.selectedRows,
  spinnerActions: state.system.spinnerActions,
});

// mapping actions via props
export default connect(mapStateToProps, null, null, {
  forwardRef: true,
})(Toolbar);
