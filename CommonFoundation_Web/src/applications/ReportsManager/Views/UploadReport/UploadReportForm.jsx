import React, { useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button, Label } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { uploadReportActions } from "../../Redux/Actions";
import { uploadReportConstants } from "../../Constants";
import {
  allSharedComponents,
  addInvalidationClass,
  checkOnBlurValidation,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../shared";
import {
  GENERIC_CRUD,
  SCREEN_ELEMENT_TYPES,
  APPLICATIONS,
} from "../../../../system";
import { CustomStyle } from "../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = uploadReportConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const UploadReportForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedFiles, setSelectedFiles] = useState([]);
  const [selectedDataSource, setSelectedDataSource] = useState(
    props.model.dataSource ? props.model.dataSource : null
  );
  const [selectedRoles, setSelectedRoles] = useState(
    props.model.roles ? props.model.roles : []
  );
  const [selectedApplications, setSelectedApplications] = useState(
    props.model.applications ? props.model.applications : []
  );
  const [selectedReportType, setSelectedReportType] = useState(
    props.model.reportType ? props.model.reportType : null
  );
  const [isActivated, setIsActivated] = useState(props.model.isActivated);

  const fileSelectedHandler = (event) => {
    const files = event.target.files;
    setSelectedFiles(files);
  };

  const handleSubmit = (event, values) => {
    if (
      selectedDataSource === null ||
      selectedReportType === null ||
      selectedRoles === null ||
      selectedRoles.length === 0 ||
      selectedApplications === null ||
      selectedApplications.length === 0
    ) {
      return;
    }

    let rolesIds = selectedRoles.map((role) => role.id);
    let applicationsIds = selectedApplications.map(
      (application) => application.id
    );

    let dataToSend = {
      reportName: values.reportName,
      reportMenuName: values.reportMenuName,
      description: values.description,
      dataSourceName: selectedDataSource.dataSourceName,
      reportTypeId: selectedReportType ? selectedReportType.id : null,
      isActivated: isActivated,
      rolesIds: [...rolesIds],
      applicationIds: [...applicationsIds],
    };
    let formdata = new FormData();

    [...selectedFiles].forEach((file) => {
      formdata.append("file", file);
    });

    // update case
    if (props.model.id) {
      dataToSend = { ...dataToSend, id: props.model.id, isActive: true };

      formdata.append("reportsModel", JSON.stringify(dataToSend));
      props.updateItem(props.model.id, formdata, props.gridState);
    }
    //add case
    else {
      formdata.append("reportsModel", JSON.stringify(dataToSend));
      props.addItem(formdata, props.gridState);
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="form-height-without-tabs scrollable">
            <AvForm
              className="form"
              id="UploadReportForm"
              onValidSubmit={handleSubmit}
            >
              <div className="row m-0">
                <FormInputWrapper
                  label="report_name"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_report_name"
                >
                  <AvField
                    type="text"
                    name="reportName"
                    maxLength="50"
                    required
                    className="input-height"
                    value={t(props.model.reportName)}
                    disabled={props.model.disabled}
                    errorMessage={t("configurational_data_field")}
                    validate={{
                      required: { value: true },
                      pattern: { value: /^[A-Za-z0-9\s]+$/ },
                    }}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="report_menu_name"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_report_menu_name"
                >
                  <AvField
                    type="text"
                    name="reportMenuName"
                    maxLength="50"
                    required
                    className="input-height"
                    value={t(props.model.reportMenuName)}
                    disabled={props.model.disabled}
                    errorMessage={t("configurational_data_field")}
                    validate={{
                      required: { value: true },
                      pattern: { value: /^[A-Za-z0-9\s]+$/ },
                    }}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="report_description"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_report_description"
                >
                  <AvField
                    type="text"
                    name="description"
                    maxLength="50"
                    required
                    className="input-height"
                    value={t(props.model.description)}
                    disabled={props.model.disabled}
                    errorMessage={t("configurational_data_field")}
                    validate={{
                      required: { value: true },
                      pattern: { value: /^[A-Za-z0-9\s]+$/ },
                    }}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="data_source"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_data_source"
                >
                  <Select
                    isDisabled={props.model.disabled}
                    maxMenuHeight={250}
                    name="dataSource"
                    options={props.allDataSource}
                    value={selectedDataSource}
                    getOptionLabel={(x) => x.dataSourceName}
                    getOptionValue={(x) => x.id}
                    className="react-select"
                    classNamePrefix="react-select"
                    onChange={setSelectedDataSource}
                    onBlur={(e) =>
                      checkOnBlurValidation(e, selectedDataSource, 0)
                    }
                    placeholder={t("select_data_source")}
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="report_applications"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_applications"
                >
                  <Select
                    styles={CustomStyle}
                    isDisabled={props.model.disabled}
                    maxMenuHeight={250}
                    isMulti
                    name="applications"
                    options={APPLICATIONS}
                    value={selectedApplications}
                    getOptionLabel={(x) => t(x.name)}
                    getOptionValue={(x) => x.id}
                    className="custom_zIndex"
                    classNamePrefix=""
                    onChange={setSelectedApplications}
                    onBlur={() =>
                      addInvalidationProperty(
                        selectedApplications ? selectedApplications : [],
                        0
                      )
                    }
                    onMenuOpen={() =>
                      removeValidationProperty(
                        selectedApplications ? selectedApplications : [],
                        0
                      )
                    }
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="report_type"
                  isRequired
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_report_type"
                >
                  <Select
                    isDisabled={props.model.disabled}
                    maxMenuHeight={250}
                    name="reportTypeId"
                    options={props.allReportsType}
                    value={selectedReportType}
                    getOptionLabel={(x) => x.name}
                    getOptionValue={(x) => x.id}
                    className="react-select"
                    classNamePrefix="react-select"
                    onChange={setSelectedReportType}
                    onBlur={(e) =>
                      checkOnBlurValidation(e, selectedReportType, 1)
                    }
                  />
                </FormInputWrapper>
                <FormInputWrapper
                  label="reports"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_reports"
                >
                  <input
                    type="file"
                    id="file"
                    name="file"
                    accept=".repx"
                    onChange={fileSelectedHandler}
                    style={{ border: "none" }}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>

                <div className="col-md-6 col-sm-6 col-12 d-flex align-items-center">
                  <label className="toggle-btn ml-0" htmlFor="active_toggle">
                    <input
                      className="toggle-btn__input"
                      type="checkbox"
                      name="active_toggle"
                      id="active_toggle"
                      checked={isActivated}
                      onChange={() => setIsActivated(!isActivated)}
                      disabled={props.model.disabled}
                    />
                    <span className="toggle-btn__input-label switch__button" />
                    <span className="toggle__label ml-3 mr-3">
                      {isActivated ? t("report_active") : t("report_in_active")}
                    </span>
                  </label>
                </div>

                <div
                  className="col-12 multi-select-height px-1"
                  style={{ height: "130px" }}
                >
                  <Label>
                    {t("roles")}
                    <span className="required-class"> *</span>
                  </Label>
                  <Protect
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_roles"
                  >
                    <Select
                      styles={CustomStyle}
                      isDisabled={props.model.disabled}
                      maxMenuHeight={250}
                      isMulti
                      name="roles"
                      options={props.allRoles}
                      value={selectedRoles}
                      getOptionLabel={(x) => x.roleDescription}
                      getOptionValue={(x) => x.id}
                      className=""
                      classNamePrefix=""
                      onChange={setSelectedRoles}
                      onBlur={() =>
                        addInvalidationProperty(
                          selectedRoles ? selectedRoles : [],
                          1
                        )
                      }
                      onMenuOpen={() =>
                        removeValidationProperty(
                          selectedRoles ? selectedRoles : [],
                          0
                        )
                      }
                    />
                  </Protect>
                </div>
                {!props.model.isActive ? (
                  <FormInputWrapper
                    label="is_active"
                    itemName="field_isActive"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  >
                    <CustomCheckbox
                      id="isActive"
                      name="isActive"
                      value={props.model.isActive}
                      disabled={props.model.disabled}
                      className="custom-control custom-checkbox z-index"
                    />
                  </FormInputWrapper>
                ) : (
                  ""
                )}
              </div>
            </AvForm>
          </div>
          <hr />
          {spinner(CREATE + UPDATE) > -1 ? (
            <div className="text-center">
              <div className="spinner">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Protect
              itemType={SCREEN_ELEMENT_TYPES.BUTTON}
              itemName="btn_submit"
            >
              <Button
                type="submit"
                color="success"
                form="UploadReportForm"
                className="submit-button"
                disabled={props.model.disabled}
                onClick={() => {
                  addInvalidationClass(selectedDataSource, selectedReportType);
                  addInvalidationProperty(selectedApplications, 0);
                  addInvalidationProperty(selectedRoles, 1);
                }}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            </Protect>
          )}
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  allRoles: state.role.allRoles,
  allDataSource: state.uploadReport.allDataSource,
  allReportsType: state.uploadReport.allReportsType,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(uploadReportActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(uploadReportActions.updateItem(id, data, gridState)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(UploadReportForm);
