import React, { useState, useEffect } from "react";
import Select from "react-select";
import { toast } from "react-toastify";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Col, Container, Row, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import {
  AvForm,
  AvField,
  AvCheckbox,
  AvCheckboxGroup,
} from "availity-reactstrap-validation";
import {
  customToast,
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { CONTACT_TYPE, contactsConstants } from "../../../Constants";
import { SCREEN_ELEMENT_TYPES, GENERIC_CRUD } from "../../../../../system";
import { contactsActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const { COMPONENT_NAME } = contactsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const GeneralTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [userStatus, setUserStatus] = useState(false);
  const [selectedContactType, setSelectedContactType] = useState([]);
  const [selectedOrganization, setSelectedOrganization] = useState([]);

  const handleSubmit = (event, values) => {
    // Bulk update case
    if (props.isMultiEditEnabled) {
      let selectedRowsIds = [];
      props.selectedRows.forEach((row) => {
        selectedRowsIds = [...selectedRowsIds, row.id];
      });
      let dataToSend = {
        status: userStatus,
        contactIds: selectedRowsIds,
        contactTypeIds: selectedContactType,
        organizationIds: selectedOrganization.map(
          (organization) => organization.id
        ),
      };
      props.multipleUpdateItem(dataToSend, props.gridState);
    } else {
      if (
        values.mobile === "" &&
        values.email === "" &&
        values.telephone === ""
      ) {
        customToast(t("select_atleast_from_three_field"), toast.TYPE.ERROR);
        return;
      }
      if (selectedOrganization.length === 0) {
        return;
      }
      let dataToSend = {
        ...values,
        contactTypes: selectedContactType,
        organizations: selectedOrganization,
        status: userStatus,
      };
      props.setFormState({ ...props.formState, ...dataToSend });
      props.nextTab();
    }
  };

  const contactTypeHandler = (e) => {
    e.persist();
    const value = parseInt(e.target.value);
    // add to application list
    if (e.target.checked) {
      setSelectedContactType([...selectedContactType, value]);
    } else {
      // remove from application list
      setSelectedContactType(
        selectedContactType.filter((contactType) => contactType !== value)
      );
    }
  };

  useEffect(() => {
    setUserStatus(props.formState.status);
    setSelectedOrganization(props.formState.organizations);
    setSelectedContactType(
      props.formState.contactTypes.map((x) => (x.id ? x.id : x))
    );
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="contactForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              {props.isMultiEditEnabled ? (
                ""
              ) : (
                <>
                  <FormInputWrapper
                    isRequired
                    label="contacts_name"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_contacts_name"
                  >
                    <AvField
                      required
                      type="text"
                      name="name"
                      maxLength="50"
                      className="input-height"
                      value={props.formState.name}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    isRequired
                    label="contacts_surname"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_contacts_surname"
                  >
                    <AvField
                      required
                      type="text"
                      name="surname"
                      maxLength="50"
                      className="input-height"
                      value={props.formState.surname}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="organizations"
                    isRequired
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_organizaionId"
                  >
                    <Select
                      isMulti
                      styles={CustomStyle}
                      name="organizaionId"
                      options={props.allOrganizations}
                      value={selectedOrganization}
                      onChange={(e) => {
                        setSelectedOrganization(e);
                      }}
                      maxMenuHeight={200}
                      getOptionLabel={(x) => t(x.name)}
                      getOptionValue={(x) => x.id}
                      className="z-index1"
                      classNamePrefix=""
                      isDisabled={props.model.disabled}
                      onBlur={() =>
                        addInvalidationProperty(
                          selectedOrganization ? selectedOrganization : [],
                          0
                        )
                      }
                      onMenuOpen={() =>
                        removeValidationProperty(
                          selectedOrganization ? selectedOrganization : [],
                          0
                        )
                      }
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="contacts_phoneNumber"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_contacts_phoneNumber"
                  >
                    <AvField
                      type="text"
                      name="mobile"
                      maxLength="50"
                      className="input-height"
                      value={props.formState.mobile}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="contacts_email"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_contacts_email"
                  >
                    <AvField
                      type="email"
                      name="email"
                      maxLength="50"
                      className="input-height"
                      value={props.formState.email}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                  <FormInputWrapper
                    label="contacts_fixed_line"
                    itemType={SCREEN_ELEMENT_TYPES.FIELD}
                    itemName="field_contacts_fixed_line"
                  >
                    <AvField
                      type="text"
                      maxLength="50"
                      name="telephone"
                      className="input-height"
                      value={props.formState.telephone}
                      disabled={props.model.disabled}
                    />
                  </FormInputWrapper>
                </>
              )}
              <FormInputWrapper
                isRequired={!props.isMultiEditEnabled}
                label="contacts_contact_type"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_contact_type"
              >
                <AvCheckboxGroup
                  required={!props.isMultiEditEnabled}
                  name="contactTypes"
                  className="custom_checkbox"
                  value={selectedContactType}
                >
                  <AvCheckbox
                    customInput
                    label={t("sp_operator")}
                    value={CONTACT_TYPE.SP_OPERATOR}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) => contactType === CONTACT_TYPE.SP_OPERATOR
                    )}
                  />
                  <AvCheckbox
                    customInput
                    label={t("project_manager")}
                    value={CONTACT_TYPE.PROJECT_MANAGER}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) =>
                        contactType === CONTACT_TYPE.PROJECT_MANAGER
                    )}
                  />
                  <AvCheckbox
                    customInput
                    label={t("location_manager")}
                    value={CONTACT_TYPE.LOCATION_MANAGER}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) =>
                        contactType === CONTACT_TYPE.LOCATION_MANAGER
                    )}
                  />
                  <AvCheckbox
                    customInput
                    label={t("helpdesk")}
                    value={CONTACT_TYPE.HELP_DESK}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) => contactType === CONTACT_TYPE.HELP_DESK
                    )}
                  />
                  <AvCheckbox
                    customInput
                    label={t("cit_operator")}
                    value={CONTACT_TYPE.CIT_OPERATOR}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) => contactType === CONTACT_TYPE.CIT_OPERATOR
                    )}
                  />
                  <AvCheckbox
                    customInput
                    label={t("field_engineer")}
                    value={CONTACT_TYPE.FIELD_ENGINEER}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) =>
                        contactType === CONTACT_TYPE.FIELD_ENGINEER
                    )}
                  />
                  <AvCheckbox
                    customInput
                    label={t("cit_manager")}
                    value={CONTACT_TYPE.CIT_MANAGER}
                    className="chkbox__rtl"
                    onClick={contactTypeHandler}
                    disabled={props.model.disabled}
                    checked={selectedContactType.some(
                      (contactType) => contactType === CONTACT_TYPE.CIT_MANAGER
                    )}
                  />
                </AvCheckboxGroup>
              </FormInputWrapper>
              {props.isMultiEditEnabled ? (
                <FormInputWrapper
                  label="organizations"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_organizaionId"
                >
                  <Select
                    isMulti
                    styles={CustomStyle}
                    name="organizaionId"
                    options={props.allOrganizations}
                    value={selectedOrganization}
                    onChange={(e) => {
                      setSelectedOrganization(e);
                    }}
                    maxMenuHeight={200}
                    getOptionLabel={(x) => t(x.name)}
                    getOptionValue={(x) => x.id}
                    className="z-index1"
                    classNamePrefix=""
                    isDisabled={props.model.disabled}
                  />
                </FormInputWrapper>
              ) : (
                ""
              )}
              <div className="col-md-6 col-sm-6 col-12">
                <label
                  className="toggle-btn ml-0 mb-2"
                  htmlFor="userStatus_toggle"
                >
                  <span className="toggle__label mr-0">
                    {t("contacts_user_status")}
                  </span>
                  <input
                    className="toggle-btn__input"
                    type="checkbox"
                    name="userStatus_toggle"
                    id="userStatus_toggle"
                    checked={userStatus}
                    onChange={() => setUserStatus(!userStatus)}
                    disabled={props.model.disabled}
                  />
                  <span className="toggle-btn__input-label switch__button ml-3 mr-3" />
                </label>
              </div>

              {!props.model.isActive ? (
                <FormInputWrapper
                  label="is_active"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                  itemName="field_isActive"
                >
                  <CustomCheckbox
                    className="custom-control custom-checkbox z-index"
                    name="isActive"
                    id="isActive"
                    value={props.model.isActive}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
              ) : (
                ""
              )}
            </div>
          </AvForm>
          <hr />
          {props.isMultiEditEnabled ? (
            spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3 pull-right">
                <div className="spinner spinner__svg">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="submit"
                color="success"
                form="contactForm"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )
          ) : (
            <Button
              type="submit"
              color="success"
              form="contactForm"
              className={`icon icon--right btn btn-next btn-success btn-sm ${
                props.rtl === "rtl" ? "pull-left" : "pull-right"
              } `}
              disabled={props.model.disabled}
              onClick={() => addInvalidationProperty([], 0)}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          )}
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  formState: state.contacts.formState,
  selectedRows: state.system.selectedRows,
  spinnerActions: state.system.spinnerActions,
  allOrganizations: state.organization.allOrganizations,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(contactsActions.setFormState(data)),
  multipleUpdateItem: (data, gridState) =>
    dispatch(contactsActions.multipleUpdateItem(data, gridState)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
